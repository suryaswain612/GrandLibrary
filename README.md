# GrandLibrary 📚

## 🏗️ Overview

**GrandLibrary** is a book discovery and management app, built with **.NET 6** and **React 18 (Vite + TypeScript)**, leveraging **Clean Architecture**, **DDD**, **Result Pattern**, **Repository Pattern**, **Domain Events**, and modern frontend technologies like TailwindCSS, shadcn/ui, and **RTK Query** for a dynamic and scalable user experience. It’s containerized with **Docker** and serves the UI through **Nginx**.

Book data is sourced from **OpenLibrary**, providing a vast collection of books for discovery.
---

<p align="center" style="display: flex; justify-content: space-between; align-items: center;">
    <img src="Client/src/assets/grandlibrary1.png" alt="GrandLibrary 1" style="width: 49%; margin: 0;">
    <img src="Client/src/assets/grandlibrary2.png" alt="GrandLibrary 2" style="width: 49%; margin: 0;">
</p>
<p align="center" style="display: flex; justify-content: space-between; align-items: center;">
    <img src="Client/src/assets/grandlibrary3.png" alt="GrandLibrary 3" style="width: 49%; margin: 0;">
    <img src="Client/src/assets/grandlibrary4.png" alt="GrandLibrary 4" style="width: 49%; margin: 0;">
</p>

---

## 👀 Try it out

To run the project locally:

```bash
git clone https://github.com/suryaswain612/GrandLibrary.git
```
We are using OpenLibrary for Book Data provider no API key needed.
```bash
cd GrandLibrary/
```
```bash
cp .env.example .env
```
```bash
docker-compose up --build -d
```

---

## 🔠 Configuration

- **Default Account**: Email: admin@admin.com, Password: 123456
- **Database**: PostgreSQL. DB UI - `http://localhost:5050` - Acc: **admin** - Pass: **password**
- **Cache**: Redis is used for caching. Redis UI - `http://localhost:8081`
- **API URL**: `http://localhost:8080`
- **UI URL**: `http://localhost:3000`

---

## 🔧 Built with

### Backend:

- [.NET 8](https://dotnet.microsoft.com/)
- [ASP.NET Core 8](https://github.com/dotnet/aspnetcore)
- [FluentValidation](https://github.com/FluentValidation/FluentValidation)
- [Mapster](https://github.com/MapsterMapper/Mapster)
- [CQRS & MediatR](https://github.com/jbogard/MediatR)
- [Result Pattern](https://enterprisecraftsmanship.com/posts/functional-c-handling-failures-input-errors/) for robust error handling.
- [Repository Pattern](https://martinfowler.com/eaaCatalog/repository.html)
- [Domain Events](https://www.martinfowler.com/eaaDev/DomainEvent.html) for better decoupling.
- [Serilog](https://github.com/serilog/serilog) for structured logging.
- [Redis](https://redis.io/) for caching.
- [PostgreSQL](https://www.postgresql.org/) as the relational database.
- **Custom Background Jobs**: For asynchronous tasks and scheduled operations.
- **Unit Testing**: xUnit, Moq, Shouldly.

### Frontend:

- [React 18](https://reactjs.org/)
- [Vite](https://vitejs.dev/)
- [TypeScript](https://www.typescriptlang.org/)
- [TailwindCSS](https://tailwindcss.com/)
- [shadcn/ui](https://ui.shadcn.com/)
- [FramerMotion](https://github.com/framer/motion)
- [Redux Toolkit](https://github.com/reduxjs/redux-toolkit)
- [Redux Toolkit Query](https://github.com/reduxjs/redux-toolkit)
- [React Router Dom](https://reactrouter.com/)
- [Zod](https://github.com/colinhacks/zod)

### DevOps:

- **Docker & Docker Compose**: Simplified containerization and orchestration.
- **Nginx**: High-performance reverse proxy for serving the frontend.

---

## 📚 Features

- **Book Search**: Search and discover books.
- **Book Sort**: Sort your books per genre.
- **Reading Preview**: Reading preview of any book and Author info.
- **Watchlist**: Save books to your Watchlist.
- **Like System**: Like and rate books.
- **Responsive Design**: A seamless experience on all devices.
- **High Performance**: Leveraging Redis caching and Serilog logging.

---

## ✏️ License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

---

## 👨‍💻 Show your support

Give a ⭐ if you like this project and find it helpful!

---

