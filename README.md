# RecipeVault

## Application Name
RecipeVault

## Background and Motivation
RecipeVault is a cross-platform mobile recipe manager application built using the .NET MAUI framework and C# programming language. The idea for this application came from a common everyday problem — keeping track of recipes. Many people save recipes on random notes apps, bookmarked websites, or printed sheets of paper, making it difficult to find what they need when they are actually cooking. Existing recipe apps either require an internet connection, a subscription, or are cluttered with advertisements and unnecessary features.

RecipeVault solves this by providing a clean, simple, and fully offline recipe management solution. All data is stored locally on the device using SQLite, meaning users can access their recipes anywhere — in the kitchen, on a camping trip, or anywhere else — without needing an internet connection. The app is designed to be intuitive and fast, allowing users to find, add and manage recipes with minimal effort.

The application was developed as part of the 6004CMD module to demonstrate proficiency in mobile application development using .NET MAUI, the MVVM architectural pattern, Dependency Injection, SQLite data persistence, and modern C# development practices.

## Features
RecipeVault includes the following features:

- **User Authentication** — Users can register a new account and log in using a username and password. Credentials are stored securely in the local SQLite database. The app remembers logged-in users so they do not need to log in every time they open the app.

- **Recipe Management** — Users can browse all their saved recipes on the main Recipes page. Recipes are displayed in a CollectionView with cards showing the title, category, cooking time and difficulty rating. Users can search for recipes using the SearchBar and filter by category using a Picker control.

- **Add and Edit Recipes** — Users can add new recipes or edit existing ones using the Recipe Detail page. This page includes multiple UI controls including an Entry for the title, an Editor for ingredients and steps, a Picker for category and cooking time, a Slider for difficulty rating, and a Switch to mark the recipe as a favourite.

- **Favourites** — Users can mark any recipe as a favourite by tapping the star button. Favourited recipes appear on the dedicated Favourites tab for quick access. Users can swipe left to remove a recipe from favourites.

- **Meal Planner** — The Meal Planner tab allows users to plan their meals for the entire week. Users can assign any saved recipe to a specific day and meal slot — Breakfast, Lunch or Dinner. The planner displays all seven days of the week with their planned meals.

- **Delete Recipes** — Users can swipe left on any recipe in the list to reveal a delete button. A confirmation dialog prevents accidental deletions.

## Technical Implementation
RecipeVault is built using the following technologies and patterns:

- **.NET MAUI** — The app targets Android and Windows platforms from a single codebase using the .NET Multi-platform App UI framework.

- **MVVM Pattern** — All pages follow the Model-View-ViewModel pattern. ViewModels inherit from ObservableObject provided by CommunityToolkit.Mvvm. Properties use the ObservableProperty attribute for automatic change notification, and commands use the RelayCommand attribute.

- **Dependency Injection** — Services and ViewModels are registered in MauiProgram.cs using the built-in Microsoft.Extensions.DependencyInjection container. The DatabaseService is registered as a Singleton so only one database connection is ever open. ViewModels and Pages are registered as Transient.

- **SQLite Database** — All data is persisted locally using the sqlite-net-pcl library. The DatabaseService handles all CRUD operations asynchronously to avoid blocking the UI thread.

- **CommunityToolkit.Maui** — Used for EventToCommandBehavior to handle page lifecycle events in MVVM-friendly way.

## Pages
1. Login Page
2. Register Page
3. Recipes Page
4. Recipe Detail Page
5. Favourites Page
6. Meal Planner Page

## Developer
Manrajpreet Kaur
Coventry University
6004CMD Mobile Application Development
