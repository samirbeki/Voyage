# VOYAGE - ASP.NET Core MVC Travel Planner

![.NET](https://img.shields.io/badge/.NET-10.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/EF%20Core-10.0-6C3483)
![SQL Server](https://img.shields.io/badge/SQL%20Server-EF%20Core-CC2927?logo=microsoftsqlserver&logoColor=white)
![SignalR](https://img.shields.io/badge/SignalR-live%20updates-0078D4)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5-7952B3?logo=bootstrap&logoColor=white)
![Tests](https://img.shields.io/badge/tests-742%20passing-2EA44F)
![Coverage](https://img.shields.io/badge/coverage-98.3%25-2EA44F)

VOYAGE is a web application for discovering travel destinations and planning trips from the first idea
to the last day of the trip.

When people plan a trip, the information is usually spread across notes, bookmarks, chat messages and
spreadsheets. VOYAGE keeps it in one place. Travelers browse destinations, read reviews and tips from
other people, save the places they like and build their own trips with dates, a budget and the places
they want to visit. While they prepare, they track their expenses, tick off a packing list and check the
weather forecast for the trip dates. When everything is ready, they can share a read-only link with
friends or download the whole plan as a PDF.

The project started as my exam project for the ASP.NET Fundamentals course at SoftUni and was extended
for ASP.NET Advanced with areas, roles, a separate service layer, real-time updates, unit tests and
online hosting.

**Live version:** [https://voyage.runasp.net](https://voyage.runasp.net)
(you can log in with the [demo accounts](#demo-accounts) below)

![Home page](screenshots/home.jpg)

## Contents

- [Screenshots](#screenshots)
- [Features](#features)
- [Roles and Permissions](#roles-and-permissions)
- [Demo Accounts](#demo-accounts)
- [Seed Data](#seed-data)
- [Architecture](#architecture)
- [Services](#services)
- [Design Decisions](#design-decisions)
- [Project Structure](#project-structure)
- [Database](#database)
- [Validation Rules](#validation-rules)
- [Security](#security)
- [Real-Time Updates with SignalR](#real-time-updates-with-signalr)
- [External Services](#external-services)
- [Technologies](#technologies)
- [How to Run](#how-to-run)
- [Tests and Code Coverage](#tests-and-code-coverage)
- [Continuous Integration](#continuous-integration)
- [Hosting](#hosting)
- [Main Pages](#main-pages)
- [Author](#author)

## Screenshots

<table>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/home-stats.jpg" alt="Home statistics" /><br /><sub>Home: site statistics</sub></td>
    <td width="50%" valign="top"><img src="screenshots/popular-destinations.jpg" alt="Popular destinations" /><br /><sub>Home: popular destinations</sub></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/destinations.jpg" alt="Destinations" /><br /><sub>Destinations: search, filter, sort and pagination</sub></td>
    <td width="50%" valign="top"><img src="screenshots/categories.jpg" alt="Categories" /><br /><sub>Categories with the number of destinations</sub></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/destination-details.jpg" alt="Destination details" /><br /><sub>Destination details (Plitvice Lakes)</sub></td>
    <td width="50%" valign="top"><img src="screenshots/destination-weather-map.jpg" alt="Weather and map" /><br /><sub>Weather forecast and map</sub></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/destination-reviews.jpg" alt="Expert tips and reviews" /><br /><sub>Expert tips, reviews, likes and comments</sub></td>
    <td width="50%" valign="top"><img src="screenshots/favorites.jpg" alt="Favorites" /><br /><sub>Favorites with search and sorting</sub></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/my-trips.jpg" alt="My trips" /><br /><sub>My Trips: upcoming and past trips</sub></td>
    <td width="50%" valign="top"><img src="screenshots/trip-details.jpg" alt="Trip details" /><br /><sub>Trip details: budget, expenses and spending chart</sub></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/packing-list.jpg" alt="Packing list" /><br /><sub>Packing list grouped by category</sub></td>
    <td width="50%" valign="top"><img src="screenshots/statistics.jpg" alt="Statistics" /><br /><sub>Personal travel statistics</sub></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/validation.jpg" alt="Client-side validation" /><br /><sub>Validation in the browser: length and range</sub></td>
    <td width="50%" valign="top"><img src="screenshots/validation-trip.jpg" alt="Server-side validation" /><br /><sub>Validation on the server: dates and destinations</sub></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/delete-confirmation.jpg" alt="Delete confirmation" /><br /><sub>Delete confirmation</sub></td>
    <td width="50%" valign="top"><img src="screenshots/admin.jpg" alt="Admin area" /><br /><sub>Admin area: managing travel experts</sub></td>
  </tr>
  <tr>
    <td width="50%" valign="top"><img src="screenshots/login.jpg" alt="Login" /><br /><sub>Login page</sub></td>
    <td width="50%" valign="top"><img src="screenshots/light-mode.jpg" alt="Light theme" /><br /><sub>Light theme</sub></td>
  </tr>
</table>

## Features

### Destinations

- 21 seeded destinations in 8 categories, each with an image, a country, a longer description and map
  coordinates
- Search by name or country and filter by category
- Sorting by name (A-Z, Z-A), by popularity (how many trips include the destination), by highest rating
  and by distance from the user
- "Nearest" sorting asks the browser for the user's location and shows the distance in kilometres on
  every card. If the location is not available, the list falls back to sorting by name
- Pagination with 12 destinations per page. The search text, the category and the sorting are kept when
  you change the page
- Every card shows the average rating and the number of reviews
- Details page with:
  - the full description
  - an interactive map (Leaflet and OpenStreetMap) with a "Get directions" link
  - the current weather and a 5-day forecast
  - up to 3 similar destinations from the same category
  - expert tips and reviews
  - a "Plan a trip here" button that opens the new trip form with this destination already selected
- Deleting a destination is a soft delete. It disappears from the site, but trips that already include
  it keep working

### Categories

- 8 seeded categories: Beach, Mountains, City Break, Culture, Nature, Adventure, Wellness and Winter
- Each category shows how many destinations it has. Clicking the number opens the destinations list
  filtered by that category
- A category cannot be deleted while it still has active destinations

### Reviews, Likes and Comments

- Every logged-in user can write one review per destination: a rating from 1 to 5 stars and a comment
- Users can edit and delete their own reviews. Edited reviews are marked as "(edited)"
- Reviews from travel experts are shown first and have a "Travel Expert" badge
- Users can like reviews of other people (not their own). A second click removes the like
- Users can reply to a review with a comment, and edit or delete their own comments
- Likes and comments are updated live for everyone who has the page open (see
  [SignalR](#real-time-updates-with-signalr))
- The average rating is calculated only from visible reviews and is shown with one decimal place
- E-mail addresses are never shown publicly. Authors are shown with the part of the e-mail before "@"

### Expert Tips

- The administrator can give the Travel Expert role to any user
- A travel expert can add one short practical tip per destination, and edit or delete it later
- Tips are shown in their own section above the reviews
- If a user loses the Travel Expert role, their tips are hidden automatically

### Favorites

- Users save destinations to their favorites with a heart button. The button works without reloading
  the page
- The details page shows how many travelers saved the destination
- My Favorites page with search, sorting (recently added, oldest first, name, top rated) and pagination
  (9 per page)
- Up to 100 favorites per user

### Trips

- Create, view, edit and delete your own trips
- A trip has a title, start and end date, budget, description, cover image and one or more destinations
- If no cover image is set, the image of the first destination is used
- The status is calculated from the dates:
  - Upcoming: the trip has not started yet
  - Ongoing: today is between the start and the end date
  - Completed: the end date has passed
- My Trips is split into upcoming and past trips
- The details page shows a countdown that changes with the status, for example "26 days to go",
  "Day 2 of 5" or "Ended 3 days ago"
- "Plan a trip like this" creates a new trip from an existing one. The destinations, the budget and the
  length of the trip are copied, the new dates start from today, and the packing list is copied with all
  items marked as not packed
- Export to PDF: the trip, the destinations, the budget, every expense and the packing list in one
  document

### Expenses and Budget

- Each trip has its own expenses with a title, an amount, a category and a date
- Categories: Transport, Accommodation, Food, Activities, Shopping and Other
- The budget panel shows the total budget, how much is spent, how much is left and the budget per day
- A progress bar turns orange when 90% of the budget is used and red when the trip is over budget
- A chart shows how the money is split between the categories
- The date of an expense must be inside the trip dates. If the user tries to change the trip dates so
  that some expenses fall outside, the change is stopped with a clear message

### Packing List

- Every trip has a packing list grouped by category: Clothing, Toiletries, Electronics, Documents,
  Health and Other
- Items have a name and a quantity. The same item cannot be added twice to the same trip
- Items are marked as packed with one click, without reloading the page, and a progress bar shows how
  much is packed
- "Add essentials" adds 14 common items at once (documents, chargers, toiletries, clothes, medicine).
  The number of clothes depends on the length of the trip, and items that are already on the list are
  skipped
- "Unpack all" marks everything as not packed again, which is useful for the next trip
- After an item is added, the form keeps the same category, so several items of one type can be added
  quickly
- Up to 200 items per trip
- Reminder: if a trip starts in the next 7 days and its list is not fully packed, a reminder appears on
  the Home page and on My Trips

### Weather

- The details page of every destination shows the current temperature, the wind and a 5-day forecast
- The trip details page shows the forecast for each destination, but only for the days of the trip
- The forecast covers up to 16 days ahead. For trips that start later, the page says from which date
  the forecast will be available
- Weather data comes from the free Open-Meteo API and is cached for one hour, so the external service
  is not called on every page view. If the service does not answer, the rest of the page still works

### Sharing a Trip

- The owner can create a read-only link for a trip and send it to friends or family
- People with the link see the dates, the destinations and the travel costs by category, but cannot
  change anything. They do not need an account
- The owner can create a new link (the old one stops working) or stop sharing at any time
- From the shared page a logged-in user can use the trip as a template for their own trip

### My Statistics

A personal page with numbers about the user's travels:
- number of trips by status, days traveled, destinations and countries visited
- planned budget, money spent, average spent per day and trips over budget
- spending by category and the top 5 countries
- the next trip and the most expensive trip
- reviews written, average rating given and number of favorites

### Public Profiles

- Every user has a public profile page with their reviews, number of likes received, average rating
  and the countries they wrote about
- Travel experts also show their tips and an expert badge
- Clicking the name of a review author opens their profile

### Admin Area

Available only for the Administrator role:
- manage destinations: list with search, filter and sorting, add, edit and soft delete
- manage categories: add, edit and delete
- manage travel experts: search users by e-mail, give or remove the Travel Expert role

### Moderator Area

Available for the Moderator and Administrator roles:
- list of all reviews with filters (all, visible, hidden) and pagination
- hide a review (the author still sees it, marked as "Hidden by a moderator") or show it again
- delete reviews that break the rules
- on the destination page moderators also see the hidden reviews and can remove comments and expert tips

### Other

- Dark mode. By default the site follows the theme of the operating system. The user can switch it with
  the sun/moon button, and the choice is saved in the browser
- Responsive layout for desktop, tablet and phone
- Custom pages for 404, for other client errors and for server errors
- Success and error messages after every action
- Confirmation page before every delete
- Text fields are trimmed automatically and repeated spaces in names are removed
- Clear validation messages for empty or invalid numbers and dates instead of the default ASP.NET ones
- In the account settings users can change their e-mail and password, turn on two-factor login and
  download their personal data
- When a user deletes their account, all their data is deleted too: trips, expenses, packing lists,
  reviews, comments, likes, tips and favorites

## Roles and Permissions

| Action | Guest | User | Travel Expert | Moderator | Administrator |
|---|:---:|:---:|:---:|:---:|:---:|
| Browse destinations, categories, reviews and profiles | ✓ | ✓ | ✓ | ✓ | ✓ |
| Open a shared trip link | ✓ | ✓ | ✓ | ✓ | ✓ |
| Write reviews, likes and comments | | ✓ | ✓ | ✓ | ✓ |
| Favorites, trips, expenses, packing list, statistics | | ✓ | ✓ | ✓ | ✓ |
| Write expert tips | | | ✓ | | |
| Hide, show and delete reviews, comments and tips | | | | ✓ | ✓ |
| Manage destinations, categories and travel experts | | | | | ✓ |

Every new user gets the User role when they register. Each user sees only their own trips, expenses
and packing lists. If someone tries to open another user's trip by changing the id in the address bar,
the application returns 404.

If a guest opens a page that requires login, they are redirected to the login page and after logging in
they are sent back to the page they wanted.

## Demo Accounts

The accounts are created automatically when the application starts for the first time.

| Role | E-mail | Password |
|---|---|---|
| Administrator | admin@voyage.test | Admin123! |
| Moderator | moderator@voyage.test | Moderator123! |
| User | demo@voyage.test | Demo2026@ |
| Travel Expert | maria@voyage.test | Maria2026@ |
| Travel Expert | georgi@voyage.test | Georgi2026@ |

There are seven more users with the same password pattern (name with a capital letter + `2026@`):
ivan, elena, nikolay, petya, stefan, ana and dimitar, all `@voyage.test`.

The demo account has three trips: one that starts about two weeks after the data is seeded, one about a
month and a half later, and one that has already ended. Together with the trips of the other users, all
trip states (upcoming, ongoing and completed) can be seen right away.

## Seed Data

The site has real content from the first start, so it does not look empty:

| Data | Count | How it is added |
|---|---:|---|
| Categories | 8 | EF Core migrations (`HasData`) |
| Destinations | 21 | EF Core migrations (`HasData`) |
| Roles | 4 | seeder on startup |
| Users | 12 | seeder on startup (1 administrator, 1 moderator, 10 users) |
| Trips | 21 | seeder on startup |
| Expenses | 103 | seeder on startup |
| Packing items | 155 | seeder on startup |
| Reviews | 54 | seeder on startup |
| Expert tips | 10 | seeder on startup |
| Favorites | 43 | seeder on startup |

The trip dates are calculated from the date when the data is seeded. Because of this, a new database
always starts with upcoming, ongoing and completed trips, no matter on which day it is created.

All seeders are safe to run more than once. They check what already exists and add only what is
missing, so restarting the application never creates duplicates.

## Architecture

The solution is split into seven projects. Each project has one job, and the references go in one
direction only, so the lower layers know nothing about the web layer.

| Project | What it contains | References |
|---|---|---|
| **Voyage.Common** | Constants for validation, paging, roles and weather, error and success messages, small helpers (text normalizer, distance calculation, enum display names) | none |
| **Voyage.Data.Models** | The entities and enums | Common |
| **Voyage.Data** | `ApplicationDbContext`, Fluent API configurations, migrations, seeders and a custom `UserManager` | Common, Data.Models |
| **Voyage.Web.ViewModels** | View models and form models with their validation attributes | Common, Data.Models |
| **Voyage.Services** | All business logic: 19 services with interfaces, the SignalR hub and notifier, the PDF generator and the weather client | Common, Data, Data.Models, Web.ViewModels |
| **Voyage.Web** | Controllers, views, areas (Admin, Moderator, Identity), view components, model binding and static files | all of the above |
| **Voyage.Services.Tests** | xUnit tests for the services, the view models, the seeders and the helpers | Services |

How a request is handled:

1. The controller receives the request, checks the model state and gets the id of the logged-in user
2. The controller calls a service through its interface
3. The service works with the database through `ApplicationDbContext` and returns a view model
4. The controller passes the view model to the Razor view

Controllers do not contain business logic, and entities are never passed directly to the views. The
services return view models or small result types (for example `FavoriteResult.LimitReached`), and the
controller decides which message to show.

All services are registered with dependency injection in `ServiceCollectionExtensions`, so `Program.cs`
stays short and only describes the order of the middleware.

## Services

All business logic is in the `Voyage.Services` project. Every service has an interface in `Contracts/`,
and the controllers work only with the interfaces.

| Service | What it does |
|---|---|
| `CategoryService` | List, add, edit and delete categories; checks for duplicate names and for active destinations before delete |
| `DestinationService` | Search, filter, sort (also by distance) and page destinations; details page; add, edit and soft delete |
| `TripService` | My Trips, create, edit and delete trips; trip status, countdown and budget data for the details page |
| `ExpenseService` | Add, edit and delete expenses; checks that the date is inside the trip dates |
| `PackingService` | Packing list, packed / not packed, "Add essentials", "Unpack all" and packing reminders |
| `TripTemplateService` | "Plan a trip like this": prepares a new trip form from an existing or shared trip and copies the packing list |
| `TripSharingService` | Creates, renews and stops read-only share links and loads the shared trip |
| `TripPdfService` | Builds the PDF file of a trip with QuestPDF |
| `TripWeatherService` | Weather forecast for every destination of a trip, only for the days of the trip |
| `WeatherService` | Calls Open-Meteo (geocoding and forecast) and caches the answer for one hour |
| `ReviewService` | Reviews and average rating of a destination; edit and delete own reviews; moderation (hide, show, delete) |
| `ReviewLikeService` | Like and unlike a review (not your own) |
| `ReviewCommentService` | Add, edit and delete comments on reviews |
| `ExpertTipService` | Expert tips: add, edit and delete by the expert, delete by a moderator |
| `FavoriteService` | Add and remove favorites, the limit of 100, My Favorites page with search and sorting |
| `TravelExpertService` | Search users and give or remove the Travel Expert role |
| `ProfileService` | Public profile of a user with reviews, likes received and tips |
| `StatisticsService` | My Statistics page |
| `HomeService` | Site statistics and popular destinations for the Home page |

`ReviewActivityNotifier` and `DestinationHub` send the SignalR messages for likes and comments (see
[SignalR](#real-time-updates-with-signalr)).

## Design Decisions

- **Thin controllers, logic in services.** Controllers only check the model state, call a service and
  choose a view or a message. Because the logic is in a separate project, it can be tested without
  starting the web application.
- **View models instead of entities.** Views and forms never get the entities directly. A form model has
  only the fields the user is allowed to change, so extra fields sent in the request are ignored.
- **The owner check is part of the query.** Every service method for trips, expenses and packing items
  takes the id of the logged-in user and filters by it. If the trip belongs to someone else, the method
  returns `null` and the user gets 404, so it is not even visible that the trip exists.
- **Result types for expected situations.** Things like "the limit is reached", "this item is already
  on the list" or "you cannot like your own review" are normal cases, not errors. The services return a
  small result (for example `FavoriteResult` or `PackingResult`) and the controller shows the right
  message. Exceptions are left for real errors.
- **Soft delete with global query filters.** Destinations, reviews and comments are marked as deleted
  instead of being removed. Old trips that include a deleted destination still open correctly, and the
  filters make sure deleted rows never appear anywhere on the site.
- **Two protections against duplicates.** A double click can send the same request twice. The services
  take an SQL Server application lock before they add a favorite or a packing item, and the unique
  indexes in the database stop anything that still gets through.
- **Seed data that does not get old.** Trip dates are calculated from the day the data is seeded, so a
  new database always has upcoming, ongoing and completed trips. The seeders add only what is missing,
  so they are safe to run on every start.
- **External services must not break the page.** The weather is cached for one hour and loaded
  separately. If Open-Meteo does not answer, only the weather block is hidden.
- **Deleting an account deletes the user's data.** Most relations use `Restrict` so nothing is deleted by
  accident. Because of this, a custom `VoyageUserManager` removes the user's trips, reviews, comments,
  likes, tips and favorites in one transaction before the account itself.

## Project Structure

```
Voyage
├── .github/workflows/build.yml       build and test on every push
├── screenshots/                       images used in this README
├── src
│   ├── Voyage.Common
│   │   ├── Constants/                 validation, paging, roles, weather
│   │   ├── Messages/                  error and success messages
│   │   └── Utilities/                 text normalizer, distance, enum helpers
│   ├── Voyage.Data
│   │   ├── Configurations/            Fluent API and seed data for categories and destinations
│   │   ├── Extensions/                database lock for concurrent requests
│   │   ├── Identity/                  VoyageUserManager
│   │   ├── Migrations/
│   │   └── Seeding/                   roles, users, trips, reviews, tips, favorites
│   ├── Voyage.Data.Models
│   │   └── Enums/                     ExpenseCategory, PackingCategory
│   ├── Voyage.Services
│   │   ├── Contracts/                 service interfaces
│   │   ├── Helpers/                   weather codes, expense summaries
│   │   ├── Projections/               reusable LINQ projections
│   │   ├── Realtime/                  SignalR hub and notifier
│   │   ├── Results/                   result types returned by the services
│   │   └── Templates/                 packing essentials
│   ├── Voyage.Web
│   │   ├── Areas/Admin                destinations, categories, travel experts
│   │   ├── Areas/Moderator            reviews and expert tips moderation
│   │   ├── Areas/Identity             login, register and account pages
│   │   ├── Controllers/
│   │   ├── Extensions/                service registration and database seeding
│   │   ├── Infrastructure/            custom model binding
│   │   ├── ViewComponents/            packing reminder
│   │   ├── Views/
│   │   └── wwwroot/                   CSS, JavaScript, images
│   └── Voyage.Web.ViewModels
└── tests
    └── Voyage.Services.Tests
```

## Database

Entities:

| Entity | Main fields |
|---|---|
| Category | Name, Description |
| Destination | Name, Country, Description, ImageUrl, Latitude, Longitude, CategoryId, IsDeleted |
| Trip | Title, Description, StartDate, EndDate, Budget, CoverImageUrl, OwnerId, CreatedOn, ShareToken |
| TripDestination | TripId, DestinationId (many-to-many between trips and destinations) |
| Expense | Title, Amount, Category, Date, TripId |
| PackingItem | Name, Quantity, Category, IsPacked, CreatedOn, TripId |
| Review | Rating, Comment, CreatedOn, ModifiedOn, IsHidden, IsDeleted, AuthorId, DestinationId |
| ReviewLike | ReviewId, UserId, LikedOn |
| ReviewComment | Content, CreatedOn, ModifiedOn, IsDeleted, ReviewId, AuthorId |
| ExpertTip | Content, CreatedOn, ModifiedOn, AuthorId, DestinationId |
| Favorite | UserId, DestinationId, AddedOn |

Users and roles come from ASP.NET Core Identity (`IdentityUser`, `IdentityRole`).

Relations:
- one category has many destinations
- one user has many trips, reviews, comments, likes, tips and favorites
- trips and destinations are connected many-to-many through TripDestination
- one trip has many expenses and packing items
- one destination has many reviews, tips and favorites
- one review has many likes and comments

Rules in the database:
- unique indexes: category name; one review per user and destination (only for reviews that are not
  deleted); one tip per expert and destination; one packing item with the same name per trip; one like
  per user and review; one favorite per user and destination; share tokens
- check constraints: the end date of a trip cannot be before the start date, the budget and the expense
  amounts must be greater than 0, the rating must be between 1 and 5, the packing quantity must be
  between 1 and 99
- soft delete for destinations, reviews and comments, with global query filters that hide deleted rows
  from every query
- `Restrict` delete behavior where deleting would remove other users' data by accident (for example a
  category that still has destinations)
- indexes on the foreign keys that are used for filtering

There are 15 migrations. The first ones create the main tables, and the later ones add each new feature
on its own (expenses, reviews, favorites, packing items, expert tips, share links, coordinates, likes,
comments).

## Validation Rules

| Model | Field | Rule |
|---|---|---|
| Category | Name | required, 2 to 50 characters, unique |
| | Description | up to 500 characters |
| Destination | Name | required, 2 to 100 characters |
| | Country | required, 2 to 60 characters |
| | Description | required, 10 to 2000 characters |
| | Image URL | a full link (https://...) or a path starting with /images/ |
| | Latitude / Longitude | -90 to 90 and -180 to 180, both or none |
| | Category | required, must exist |
| | | the same name cannot be added twice in the same country |
| Trip | Title | required, 3 to 100 characters |
| | Budget | 0.01 to 1 000 000, up to 2 decimal places |
| | Start date | cannot be in the past |
| | End date | cannot be before the start date, trip up to 365 days |
| | Destinations | at least one, all must exist |
| | Description | up to 2000 characters |
| Expense | Title | required, 2 to 100 characters |
| | Amount | 0.01 to 1 000 000, up to 2 decimal places |
| | Date | must be between the start and end date of the trip |
| Packing item | Name | required, 2 to 100 characters, unique in the trip |
| | Quantity | 1 to 99 |
| | | up to 200 items per trip |
| Review | Rating | required, 1 to 5 |
| | Comment | required, 10 to 1000 characters |
| | | one review per user and destination |
| Comment | Content | required, 2 to 500 characters |
| Expert tip | Content | required, 20 to 400 characters |
| Favorites | | up to 100 per user |

All rules are checked on the server. Most of them are also checked in the browser with jQuery
Validation, so the user sees the error before the form is sent. Money fields accept a dot as the decimal
separator, and the message explains this if the user types a comma.

The most important rules are also protected in the database (unique indexes and check constraints), so
the data stays correct even if two requests arrive at the same time.

## Security

- `[Authorize]` on every controller that works with personal data, and role checks on the Admin and
  Moderator areas and on the expert tips
- Ownership checks in the services: every query for a trip, expense or packing item filters by the id of
  the logged-in user, so other people's data returns 404 instead of an error
- `[ValidateAntiForgeryToken]` on every POST action, also on the AJAX requests for favorites, likes and
  packing
- All actions that change data accept only POST requests
- Redirects after login, register and favorite changes accept only local URLs, so an open redirect is not
  possible
- Account lockout after 5 failed login attempts
- Rate limiting per user: 30 favorite changes, 60 likes and 10 comments per minute. After that the server
  answers with 429 Too Many Requests
- Concurrent requests (for example double clicks) cannot create duplicate favorites or packing items.
  The services use an SQL Server application lock and the unique indexes as a second protection
- Razor encodes all user text, so HTML or scripts in reviews and comments are shown as plain text
- Share links use random GUID tokens that cannot be guessed, and the owner can cancel them at any time
- The Leaflet and SignalR scripts from CDNs are loaded with Subresource Integrity hashes
- Security headers on every response: `X-Content-Type-Options`, `X-Frame-Options` and `Referrer-Policy`
- Search texts are limited to 100 characters, so very long URLs cannot cause database errors
- HTTPS redirection and HSTS in production
- The production connection string is not in the repository (`appsettings.Production.json` is in
  `.gitignore`)

## Real-Time Updates with SignalR

When several people look at the same destination, likes and comments appear for everyone without a
page reload.

- `DestinationHub` (`/hubs/destinations`) keeps one SignalR group per destination
- When a destination page opens, the browser joins the group of that destination
- After a like or a comment is saved, `ReviewActivityNotifier` sends a message to the group:
  - `LikesChanged` with the new number of likes, which updates the counter
  - `CommentsChanged`, after which the browser loads the new comments of that one review and puts
    them on the page, without reloading the whole page
- The hub only sends notifications. All changes still go through the normal controllers, so the
  validation, the security checks and the rate limits apply in the same way

## External Services

| Service | Used for | API key |
|---|---|---|
| [Open-Meteo](https://open-meteo.com/) | Geocoding and weather forecast | not needed |
| [OpenStreetMap](https://www.openstreetmap.org/) + [Leaflet](https://leafletjs.com/) | Map on the destination page | not needed |
| [Google Fonts](https://fonts.google.com/) | Inter and Playfair Display fonts | not needed |

The application works without any secret keys. If the weather service is not available, only the
weather block is hidden.

## Technologies

Backend:
- ASP.NET Core MVC on .NET 10, C#
- ASP.NET Core Identity with roles
- ASP.NET Core SignalR
- Rate limiting middleware
- QuestPDF for the PDF export

Data:
- Entity Framework Core 10 (code first, migrations, seed data, Fluent API)
- Microsoft SQL Server (LocalDB for development)

Frontend:
- Razor views, partial views and view components
- Bootstrap 5 and Bootstrap Icons
- Custom CSS with light and dark theme
- JavaScript for favorites, likes, comments, packing, location and weather loading
- Leaflet for the map

Testing:
- xUnit
- EF Core InMemory and SQLite in-memory databases
- coverlet and ReportGenerator for code coverage

Tools:
- Visual Studio 2026, Git, GitHub and GitHub Actions

## How to Run

Requirements:
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server LocalDB (comes with Visual Studio) or another SQL Server
- Visual Studio 2026 or the .NET CLI

1. Clone the repository:
```bash
git clone https://github.com/samirbeki/Voyage.git
cd Voyage
```

2. The connection string in `src/Voyage.Web/appsettings.json` uses LocalDB and works without changes:
```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=aspnet-Voyage.Web-6fd6618c-a292-47e9-b8ac-a2642d993f0c;Trusted_Connection=True;MultipleActiveResultSets=true;Connect Timeout=60"
}
```
If you use another SQL Server, change only the `Server` part.

3. Create the database. The migrations are in the `Voyage.Data` project.

In Visual Studio open `Voyage.slnx`, set `Voyage.Web` as the startup project, open Package Manager
Console, choose `Voyage.Data` as the default project and run:
```powershell
Update-Database
```
Or with the .NET CLI:
```bash
dotnet tool install --global dotnet-ef
dotnet ef database update --project src/Voyage.Data --startup-project src/Voyage.Web
```

4. Start the application with F5 (or Ctrl+F5) in Visual Studio, or:
```bash
dotnet run --project src/Voyage.Web
```
The site opens on https://localhost:7071. On the first start the seeders create the roles, the demo
accounts and the sample data, which takes a few seconds.

5. Log in with one of the [demo accounts](#demo-accounts) or register a new one. A new password needs at
least 6 characters, an uppercase letter, a lowercase letter, a digit and a symbol.

### If something does not work

- "Cannot open database" or a timeout on the first start: LocalDB may need a few seconds to start. Run
  `sqllocaldb start mssqllocaldb` in a terminal and start the application again.
- "Invalid object name" errors: the database was not created. Run `Update-Database` (step 3).
- `dotnet ef` is not found: install it with `dotnet tool install --global dotnet-ef`.
- `Update-Database` cannot find the migrations: check that the default project in Package Manager
  Console is `Voyage.Data`.
- The weather block does not appear: the computer needs internet access to reach Open-Meteo. The rest of
  the site works without it.

## Tests and Code Coverage

The solution has **742 unit tests** in `tests/Voyage.Services.Tests`, and all of them pass.

What is tested:
- every service: the normal case, empty and invalid input, missing data and access to another user's data
- the view models with their validation attributes
- the seeders, including that running them twice does not create duplicates
- the SignalR hub and the notifier
- the weather client with a fake HTTP handler, so the tests do not depend on the internet
- the PDF generator, also with emoji and Cyrillic text
- the custom `UserManager` that deletes all data of a user together with the account
- the helpers for text, enums and weather codes

Most tests use the EF Core InMemory provider because it is fast. Tests that need a relational
database, for example bulk updates or deleting a user together with all their data, use SQLite in
memory.

Code coverage of the service layer (`Voyage.Services`):

| Metric | Coverage |
|---|---:|
| Lines | 98.3% |
| Branches | 93.6% |
| Methods | 100% |

Run the tests:
```bash
dotnet test Voyage.slnx
```

Create a coverage report:
```bash
dotnet test Voyage.slnx --collect:"XPlat Code Coverage"
dotnet tool install --global dotnet-reportgenerator-globaltool
reportgenerator -reports:"tests/**/coverage.cobertura.xml" -targetdir:"coverage-report" -reporttypes:Html -assemblyfilters:"+Voyage.Services"
```
Then open `coverage-report/index.html` in the browser.

## Continuous Integration

GitHub Actions builds the solution and runs all tests on every push to `master` and `advanced` and on
every pull request. The workflow is in `.github/workflows/build.yml`.

## Hosting

The application is hosted on [MonsterASP.NET](https://www.monsterasp.net/) with a SQL Server database:

**[https://voyage.runasp.net](https://voyage.runasp.net)**

- published from Visual Studio with Web Deploy
- the database was created with the same migrations as the local one
- HTTPS with a Let's Encrypt certificate
- the connection string is kept in `appsettings.Production.json` on the server and is not part of the
  repository

## Main Pages

| Address | Page | Access |
|---|---|---|
| `/` | Home: site statistics, popular destinations, packing reminders | everyone |
| `/Home/About` | About the project | everyone |
| `/Destinations` | All destinations with search, filter, sorting and pagination | everyone |
| `/Destinations/Details/{id}` | Destination details, map, weather, tips and reviews | everyone |
| `/Categories` | All categories | everyone |
| `/profile/{id}` | Public profile of a user | everyone |
| `/share/{token}` | Shared trip (read-only) | everyone with the link |
| `/Trips` | My Trips | logged in |
| `/Trips/Create` | Plan a new trip | logged in |
| `/Trips/Details/{id}` | Trip details, budget, expenses, weather, sharing | owner |
| `/Trips/Pdf/{id}` | Download the trip as PDF | owner |
| `/Packing?tripId={id}` | Packing list of a trip | owner |
| `/Favorites` | My Favorites | logged in |
| `/Statistics` | My Statistics | logged in |
| `/profile` | My public profile | logged in |
| `/Admin` | Administration | Administrator |
| `/Admin/Destinations` | Manage destinations | Administrator |
| `/Admin/Categories` | Manage categories | Administrator |
| `/Admin/TravelExperts` | Give or remove the Travel Expert role | Administrator |
| `/Moderator/Reviews` | Review moderation | Moderator, Administrator |
| `/Identity/Account/Login` | Login | everyone |
| `/Identity/Account/Register` | Register | everyone |
| `/Identity/Account/Manage` | Account settings: e-mail, password, two-factor login, personal data and account deletion | logged in |

## Author

Mirko Bekirov - [github.com/samirbeki](https://github.com/samirbeki)
