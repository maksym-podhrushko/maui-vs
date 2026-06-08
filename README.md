# VS – Vote & Scout

.NET MAUI Android prototype for **VS – Vote & Scout**, an internal Swiss Studios app for reviewing talent requests, voting as a team, and starting cooperation workflows when approval is high enough.

## Features

- Scout Pool with talent request list
- Request Details with stats, campaign info, and rating breakdown
- Vote flow: Scout or Pass
- Analysis dashboard with approval and ranking data
- Deal Initiated success screen
- Info and FAQ pages via Shell flyout menu
- Dark mobile-first UI with custom VS color palette

## Tech Stack

- .NET MAUI
- C#
- XAML
- MVVM structure
- Android target

## Project Structure

```text
Models/        Data models such as TalentRequest and VoteResult
ViewModels/    Page logic and commands
Views/         XAML pages
Services/      MockDataService for prototype data
Resources/     Styles, colors, fonts, and images
```

## Run Project

1. Open the solution in Visual Studio.
2. Select an Android emulator.
3. Build the solution.
4. Start debugging.

## Current Status

Core storyboard flow is implemented:

```text
Scout Pool → Request Details → Cast Vote → Analysis → Deal Initiated
```

Remaining work includes polishing validation pages, final styling, and submission testing.
