

# HIDTest Project Description

This is a Windows application designed for testing and debugging HID (Human Interface Device) devices. The project primarily focuses on the interaction with HID devices (such as keyboards), including device detection, registration, reading input data, and handling device events.

## Project Features

- **Device Detection and Registration**: Through the `HidDeviceHookManager` class, the application can detect connected and disconnected HID devices and register these devices for subsequent operations.
- **Data Reading**: Using the `DeviceDataReader` class, the application can read data from registered devices in real time and display this data on the interface.
- **Device Event Handling**: The application can respond to device plug-in and removal events and update the user interface to reflect the current list of connected devices.
- **Logging**: All detected device paths and related information are recorded for later analysis and debugging.
- **Keyboard Hooks**: Through the Windows hook functionality in the `WindowsApi` class, the application can intercept and process global keyboard events.

## Technologies Used

- **C#**: The entire project is written in C#, taking full advantage of features provided by the .NET Framework.
- **Windows API**: Windows API functions are called via P/Invoke to achieve low-level access and control of HID devices.
- **WinForms**: The user interface is built using Windows Forms, providing an intuitive interface for operations.

## Main Classes and Components

- **`HidDeviceHookManager`**: Responsible for managing hooks for HID devices and detecting device plug-in and removal events.
- **`DeviceDataReader`**: Responsible for reading data from registered HID devices, parsing the data, and displaying it on the interface.
- **`DeviceHandleRegistry`**: Manages the registration and deregistration of device handles to ensure proper release of device resources.
- **`MainForm`**: The main form class, providing the user interface and interacting with the backend logic.
- **`WindowsApi`**: Encapsulates functions for interacting with the Windows API, used to implement low-level device operations and hook functionality.

## Installation and Execution

1. Ensure that .NET Framework 4.7.2 or a later version is installed on your system.
2. Download the project source code and extract it to a local directory.
3. Open the `HIDTest.sln` solution file using Visual Studio.
4. Build the solution and run the `HIDTest` project.

## Contributor Guidelines

If you would like to contribute to this project, please follow these steps:

1. Fork this project's repository.
2. Create a new branch (`git checkout -b feature/new-feature`).
3. Commit your changes (`git commit -am 'Add some feature'`).
4. Push to the remote branch (`git push origin feature/new-feature`).
5. Create a Pull Request.

## License

This project is licensed under the MIT License. For details, please refer to the [LICENSE](LICENSE) file.