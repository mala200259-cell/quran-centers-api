# Quran Center Management API

## How to Run the Project
1. Clone the repository and open the project in your IDE or CLI.
2. Configure the database connection and JWT settings locally using environment variables or configuration files without storing real secrets or passwords.
3. Run the database migrations or SQL script to create the tables and insert sample data (5 or more rows in main tables).
4. Start the API on `https://localhost:7278/` and import `Quran Centers API.postman_collection.json` into Postman to test the endpoints.

## Design Decision
We decided to restrict protected center management endpoints to authorized roles while focusing the assignment build on JWT authentication and the core centers workflow. This approach protects sensitive center operations from unauthorized users while keeping the implementation clear and reliable. As a result, unauthorized requests are rejected cleanly while authorized users can perform the required operations.
```[cite: 10]

---

