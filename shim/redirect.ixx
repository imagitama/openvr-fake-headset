module;
#include <openvr_driver.h>
#include <cmath>
#include <cstring>

#include <d3d11.h>
#include <dxgi.h>
#pragma comment(lib, "d3d11.lib")
#pragma comment(lib, "dxgi.lib")

export module redirect;

using namespace vr;

// this class is not in use:
// I was experimenting with my own custom desktop window renderer to force overlays to be visible
// but it just does the same as the default one so I gave up
export class DisplayRedirectDevice : public TrackedDevice, public vr::IVRVirtualDisplay
{
public:
    DisplayRedirectDevice() : TrackedDevice(1) {}

    void InitD3DWindow()
    {
        vr::VRDriverLog()->Log("Redirect: Init D3D11 window");

        m_bD3DReady = false;
        m_windowThread = std::thread([this]() {
            WNDCLASSEXA wc = {};
            wc.cbSize        = sizeof(wc);
            wc.lpfnWndProc   = DefWindowProcA;
            wc.hInstance     = GetModuleHandleA(nullptr);
            wc.lpszClassName = "ShimHMDWindow";
            RegisterClassExA(&wc);

            m_hWnd = CreateWindowExA(
                0, "ShimHMDWindow", "ShimHMD",
                WS_OVERLAPPEDWINDOW | WS_VISIBLE,
                0, 0, 1920, 1080,
                nullptr, nullptr, wc.hInstance, nullptr
            );

            ShowWindow(m_hWnd, SW_SHOW);
            SetForegroundWindow(m_hWnd);
            UpdateWindow(m_hWnd);

            DXGI_SWAP_CHAIN_DESC sd = {};
            sd.BufferCount        = 1;
            sd.BufferDesc.Width   = 1920;
            sd.BufferDesc.Height  = 1080;
            sd.BufferDesc.Format  = DXGI_FORMAT_R8G8B8A8_UNORM;
            sd.BufferDesc.RefreshRate.Numerator   = 90;
            sd.BufferDesc.RefreshRate.Denominator = 1;
            sd.BufferUsage        = DXGI_USAGE_RENDER_TARGET_OUTPUT;
            sd.OutputWindow       = m_hWnd;
            sd.SampleDesc.Count   = 1;
            sd.Windowed           = TRUE;
            sd.SwapEffect         = DXGI_SWAP_EFFECT_DISCARD;

            HRESULT hr = D3D11CreateDeviceAndSwapChain(
                nullptr, D3D_DRIVER_TYPE_HARDWARE, nullptr,
                0, nullptr, 0, D3D11_SDK_VERSION,
                &sd, &m_pSwapChain,
                &m_pDevice, &featureLevel, &m_pContext
            );
            if (FAILED(hr)) { vr::VRDriverLog()->Log("Redirect: D3D11 init failed"); return; }

            ID3D11Texture2D* pBackbuffer = nullptr;
            m_pSwapChain->GetBuffer(0, __uuidof(ID3D11Texture2D), (void**)&pBackbuffer);
            m_pDevice->CreateRenderTargetView(pBackbuffer, nullptr, &m_pRTV);
            pBackbuffer->Release();

            m_bD3DReady = true;
            vr::VRDriverLog()->Log("Redirect: D3D11 window ready");

            MSG msg;
            while (GetMessageA(&msg, nullptr, 0, 0))
            {
                TranslateMessage(&msg);
                DispatchMessageA(&msg);
            }
        });
        m_windowThread.detach();
    }

    EVRInitError Activate(uint32_t unObjectId) override
    {
        vr::VRDriverLog()->Log("Redirect: Activate");

        EVRInitError err = TrackedDevice::Activate(unObjectId);
        if (err != VRInitError_None)
            return err;

        InitD3DWindow();

        return VRInitError_None;
    }

    void Deactivate() override
    {
        vr::VRDriverLog()->Log("Redirect: Deactivate");

        if (m_pRTV)      { m_pRTV->Release();       m_pRTV      = nullptr; }
        if (m_pSwapChain){ m_pSwapChain->Release(); m_pSwapChain= nullptr; }
        if (m_pContext)  { m_pContext->Release();   m_pContext  = nullptr; }
        if (m_pDevice)   { m_pDevice->Release();    m_pDevice   = nullptr; }
        if (m_hWnd)      { DestroyWindow(m_hWnd);   m_hWnd      = nullptr; }

        TrackedDevice::Deactivate();
    }


    void Present(const vr::PresentInfo_t* pPresentInfo, uint32_t unPresentInfoSize) override
    {
        // vr::VRDriverLog()->Log("Redirect.Present");

        if (!m_bD3DReady) {
            vr::VRDriverLog()->Log("Redirect.Present: Not ready");
            return;
        }

        if (!m_pSharedTexture)
        {
            m_pDevice->OpenSharedResource(
                (HANDLE)(uintptr_t)pPresentInfo->backbufferTextureHandle,
                __uuidof(ID3D11Texture2D),
                (void**)&m_pSharedTexture
            );
            if (m_pSharedTexture)
                m_pSharedTexture->QueryInterface(__uuidof(IDXGIKeyedMutex), (void**)&m_pKeyedMutex);
        }

        if (!m_pSharedTexture) {
            vr::VRDriverLog()->Log("Redirect.Present: No shared texture");
            return;
        };

        if (m_pKeyedMutex) {
            if (m_pKeyedMutex->AcquireSync(0, 10) != S_OK) {
                vr::VRDriverLog()->Log("Redirect.Present: Cannot aquire");
                return;
            }
        }

        D3D11_TEXTURE2D_DESC stagingDesc = {};
        stagingDesc.Width = 1; stagingDesc.Height = 1;
        stagingDesc.MipLevels = 1; stagingDesc.ArraySize = 1;
        stagingDesc.Format = DXGI_FORMAT_R8G8B8A8_UNORM;
        stagingDesc.SampleDesc.Count = 1;
        stagingDesc.Usage = D3D11_USAGE_STAGING;
        stagingDesc.CPUAccessFlags = D3D11_CPU_ACCESS_READ;

        ID3D11Texture2D* pBackbuffer = nullptr;
        m_pSwapChain->GetBuffer(0, __uuidof(ID3D11Texture2D), (void**)&pBackbuffer);
        m_pContext->CopyResource(pBackbuffer, m_pSharedTexture);
        m_pContext->Flush();
        pBackbuffer->Release();

        if (m_pKeyedMutex)
            m_pKeyedMutex->ReleaseSync(0);

        m_pSwapChain->Present(0, 0);
    }

    void WaitForPresent() override
    {
        // simulate vsync wait
        std::this_thread::sleep_for(std::chrono::milliseconds(11)); // ~90hz
    }

    bool GetTimeSinceLastVsync(float* pfSecondsSinceLastVsync, uint64_t* pulFrameCounter) override
    {
        static auto s_start = std::chrono::steady_clock::now();
        
        auto now = std::chrono::steady_clock::now();
        double elapsed = std::chrono::duration<double>(now - s_start).count();
        
        const double framePeriod = 1.0 / 90.0;
        *pulFrameCounter = static_cast<uint64_t>(elapsed / framePeriod);
        *pfSecondsSinceLastVsync = static_cast<float>(
            std::fmod(elapsed, framePeriod)
        );
        
        return true;
    }

    void* GetComponent(const char* pchComponentNameAndVersion) override
    {   
        vr::VRDriverLog()->Log(("Redirect.GetComponent: " + std::string(pchComponentNameAndVersion)).c_str());

        if (strcmp(pchComponentNameAndVersion, vr::IVRVirtualDisplay_Version) == 0)
            return static_cast<vr::IVRVirtualDisplay*>(this);

        return TrackedDevice::GetComponent(pchComponentNameAndVersion);
    }

    void EnterStandby() override {}

    void DebugRequest(const char* pchRequest, char* pchResponseBuffer, uint32_t unResponseBufferSize) override
    {
        if (unResponseBufferSize) pchResponseBuffer[0] = 0;
    }

private:
    ID3D11Device*           m_pDevice        = nullptr;
    ID3D11DeviceContext*    m_pContext        = nullptr;
    IDXGISwapChain*         m_pSwapChain     = nullptr;
    ID3D11RenderTargetView* m_pRTV           = nullptr;
    HWND                    m_hWnd           = nullptr;
    bool                    m_bD3DReady      = false;
    std::thread m_windowThread;
    D3D_FEATURE_LEVEL featureLevel;
    ID3D11Texture2D* m_pSharedTexture = nullptr;
    IDXGIKeyedMutex* m_pKeyedMutex    = nullptr;

protected:
    void SetProperties() override {}
};
