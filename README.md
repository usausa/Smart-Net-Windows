# Smart.Windows .NET - MVVM helper library for WPF

[![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Windows.svg)](https://www.nuget.org/packages/Usa.Smart.Windows/)

## Features

* Basic converters.
* Observable commands.
* Actions, Behaviors and Triggers.
* Markup extensions.
* Messenger.
* Resolver(DI Container) integration.
* Base class for ViewModel.

## NuGet

| Package | Note  |
|-|-|
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Windows.svg)](https://www.nuget.org/packages/Usa.Smart.Windows/) | Core library |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Windows.Extensions.svg)](https://www.nuget.org/packages/Usa.Smart.Windows.Extensions/) | Extension helpers |
| [![NuGet](https://img.shields.io/nuget/v/Usa.Smart.Windows.Hosting.svg)](https://www.nuget.org/packages/Usa.Smart.Windows.Hosting/) | Hosting helpers |

## Notes

* To start the app with `AddWpf<TApp>()`, write `Main` that builds and runs the host, set its class to `StartupObject` in the app project, and call `InitializeComponent()` in the constructor of `TApp`.

## Link

* [Smart.Mvvm](https://github.com/usausa/Smart-Net-Mvvm)
* [Smart.Resolver](https://github.com/usausa/Smart-Net-Resolver)
* [Smart.Navigation](https://github.com/usausa/Smart-Net-Navigation)
