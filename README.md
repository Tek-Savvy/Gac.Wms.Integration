# **Gac.Wms.Integration (Modular)**
This is a ready-to-clone repository generated for the coding case study. It contains a modular (clean architecture) **.NET 9** solution with:
- **API** (ASP.NET Core)
- **Domain** (Models & DTOs)
- **Infrastructure** (EF Core, Services)
- **Tests** (xUnit)
- **Docker Compose** with SQL Server
  
# **How to Build and Run Docker Image**
### **Build the Image**
From your solution root, run the command:

```bash
docker build -t gacwmsapi -f Dockerfile .
```
-t gacwmsapi gives your image a name.

### **Run the Container**
```bash
docker run -d -p 8080:80 --name gacwmsapi gacwmsapi
```
Then open: http://localhost:8080/swagger
You’ll see your Swagger UI running inside Docker.

# **How to Run this image on another system**
Run the following command on your local machine to export image:
```bash
docker save gacwmsapi -o gacwmsapi.tar
```
Copy and Load the Image
```bash
docker load -i gacwmsapi.tar
```
Run the Container
```bash
docker run -d -p 8080:80 gacwmsapi
```

# **How to Build and Run via Docker Compose YML**
Docker Compose allows the API to run together with SQL Server in containers.
This creates a self-contained environment — no manual database setup needed.

Build and Run
```bash
docker compose up --build
```

Stop Everything
```bash
docker compose down
```
This stops and removes the containers (but keeps the data volume sql_data).

Delete the Volume
```bash
docker compose down -v
```
