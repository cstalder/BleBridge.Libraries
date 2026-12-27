#define _WIN32_WINNT 0x0602 // Windows 8 minimum
#define INITGUID
#include <windows.h>
#include <setupapi.h>
#include <devpkey.h> // pour DEVPKEY_Device_FriendlyName
#include <string>
#include <vector>
#include <iostream>
#include <bluetoothleapis.h>  // <-- Définit GUID_BLUETOOTHLE_DEVICE_INTERFACE

#pragma comment(lib, "setupapi.lib")
#pragma comment(lib, "propsys.lib")
#pragma comment(lib, "bluetoothapis.lib") // <-- important pour certaines fonctions Bluetooth



void ListBLEDevicesWithFriendlyName()
{
    // Ouvre la liste des devices BLE
    HDEVINFO deviceInfoSet = SetupDiGetClassDevs(
        &GUID_BLUETOOTHLE_DEVICE_INTERFACE,
        nullptr,
        nullptr,
        DIGCF_PRESENT | DIGCF_DEVICEINTERFACE
    );

    if (deviceInfoSet == INVALID_HANDLE_VALUE)
    {
        std::wcerr << L"Erreur SetupDiGetClassDevs: " << GetLastError() << std::endl;
        return;
    }

    SP_DEVICE_INTERFACE_DATA deviceInterfaceData = {};
    deviceInterfaceData.cbSize = sizeof(SP_DEVICE_INTERFACE_DATA);
    DWORD deviceIndex = 0;

    std::wcout << L"Liste des périphériques BLE détectés:" << std::endl;

    while (SetupDiEnumDeviceInterfaces(deviceInfoSet, nullptr, &GUID_BLUETOOTHLE_DEVICE_INTERFACE, deviceIndex, &deviceInterfaceData))
    {
        DWORD requiredSize = 0;
        SetupDiGetDeviceInterfaceDetail(deviceInfoSet, &deviceInterfaceData, nullptr, 0, &requiredSize, nullptr);

        std::vector<BYTE> detailDataBuffer(requiredSize);
        PSP_DEVICE_INTERFACE_DETAIL_DATA pDetailData = reinterpret_cast<PSP_DEVICE_INTERFACE_DETAIL_DATA>(detailDataBuffer.data());
        pDetailData->cbSize = sizeof(SP_DEVICE_INTERFACE_DETAIL_DATA);

        SP_DEVINFO_DATA devInfoData = {};
        devInfoData.cbSize = sizeof(SP_DEVINFO_DATA);

        if (SetupDiGetDeviceInterfaceDetail(deviceInfoSet, &deviceInterfaceData, pDetailData, requiredSize, nullptr, &devInfoData))
        {
            WCHAR friendlyName[256] = { 0 };
            DEVPROPTYPE propertyType;
            DWORD requiredSizeFriendly = 0;

            if (SetupDiGetDevicePropertyW(
                deviceInfoSet,
                &devInfoData,
                &DEVPKEY_Device_FriendlyName,
                &propertyType,
                reinterpret_cast<PBYTE>(friendlyName),
                sizeof(friendlyName),
                &requiredSizeFriendly,
                0))
            {
                std::wcout << L"- " << friendlyName << std::endl;
            }
            else
            {
                std::wcout << L"- (Nom inconnu) " << pDetailData->DevicePath << std::endl;
            }
        }
        else
        {
            std::wcerr << L"Erreur SetupDiGetDeviceInterfaceDetail: " << GetLastError() << std::endl;
        }

        deviceIndex++;
    }

    if (GetLastError() != ERROR_NO_MORE_ITEMS)
    {
        std::wcerr << L"Erreur d'énumération: " << GetLastError() << std::endl;
    }

    SetupDiDestroyDeviceInfoList(deviceInfoSet);
}

int main()
{
    ListBLEDevicesWithFriendlyName();
    return 0;
}