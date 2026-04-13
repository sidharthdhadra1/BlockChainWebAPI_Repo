# Blockchain Web API (.NET)

## 📌 Overview
This project is a .NET Web API that integrates with blockchain data providers to fetch and store real-time data from multiple chains including ETH, BTC, DASH, and LTC.

The application follows Clean Architecture principles and is designed for scalability, maintainability, and performance.

---

## 🚀 Features

- Integration with BlockCypher APIs:
  - ETH
  - BTC (Main & Testnet)
  - DASH
  - LTC
- Stores blockchain data with timestamp (`CreatedAt`)
- Historical data retrieval (latest first)
- Swagger API documentation
- Health Checks endpoint
- CORS enabled
- Logging and validation
- Docker support

---

## 🏗️ Architecture

src/
 ├── Api/                → Controllers, Swagger, Middleware
 ├── Application/        → DTOs, Interfaces, Services
 ├── Domain/             → Entities, Models
 ├── Infrastructure/     → DB, Repositories, API clients
 ├── Persistence/        → DbContext, Configurations

tests/
 ├── UnitTests/
 ├── IntegrationTests/
 ├── FunctionalTests/

docker/
 ├── Dockerfile
 ├── docker-compose.yml

This solution follows **Clean Architecture**:

- **API Layer** → Controllers, Middleware
- **Application Layer** → Business logic, DTOs
- **Domain Layer** → Core entities
- **Infrastructure Layer** → External APIs, Repositories
- **Persistence Layer** → Database

---

## 🧩 Design Patterns Used

- Repository Pattern  
- Unit of Work  
- CQRS (optional if implemented)

---

## 🔗 External APIs

Data is fetched from BlockCypher:

- https://api.blockcypher.com/v1/eth/main  
- https://api.blockcypher.com/v1/btc/main  
- https://api.blockcypher.com/v1/dash/main  
- https://api.blockcypher.com/v1/ltc/main  

---

## 🗄️ Database

- Option: SQLite / SQL Server / NoSQL
- Stores raw API responses + timestamp
- Supports historical querying

---

## 📦 API Endpoints

| Endpoint | Description |
|--------|------------|
| /api/blockchain/eth | ETH data history |
| /api/blockchain/btc | BTC data history |
| /api/blockchain/dash | DASH data history |
| /api/blockchain/ltc | LTC data history |

---

## 🧪 Testing

- Unit Tests  
- Integration Tests  
- Functional Tests  

---

## 🐳 Docker

### Build & Run
```bash
docker-compose up --build