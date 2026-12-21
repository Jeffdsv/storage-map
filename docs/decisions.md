# Decisions

Why the project is built the way it is. Newest decision last.

## 1. C# and ASP.NET Core for the backend
Widely used in Swedish companies, especially in industry and ERP. Similar to Spring Boot, which I already know, so I can focus on the language and the platform.

## 2. React + TypeScript as a PWA for the frontend
The app must work in a storage room without mobile coverage. A PWA can be installed on the phone from the browser and work offline, without an app store.

## 3. PostgreSQL
A free and solid relational database. It runs on the PostgreSQL server I already have in Azure, so it costs nothing extra.

## 4. Offline first, sync when online
All data is stored on the phone. Changes made offline are queued and sent to the server when there is network, and new data is fetched at the same time.

## 5. Public repo, but worked on like a team
Public so employers can read the code and history. At a company it would be private. Main is protected: no direct pushes, everything goes through pull requests. With no colleague to review, CI is the reviewer.

## 6. Dockerfile and deploy from day one
A "walking skeleton": an empty app that goes all the way from code to Azure before any features are built. Deploy problems show up early instead of at the end.

## 7. Illustrated 2D view of the storage
A front view of the storage with drawn shelves and boxes, which is easy to read in a small, crowded storage room. No 3D, because it would be much more work without making the app more useful. Photos are analyzed by AI to suggest a layout, but the app draws it from its own parts so everything can be tapped and moved.

## 8. GitHub Actions for CI/CD
The code is already on GitHub, so the pipeline runs there as well, with no server of my own to keep running. Every pull request is built and tested automatically, and the result shows on the pull request. I have also used Jenkins, but it needs its own server, which is unnecessary here.