
# Gac.Wms.Integration (Modular)

This is a ready-to-clone repository generated for the coding case study.
It contains a modular (clean architecture) .NET 9 solution with:
- Api (ASP.NET Core)
- Domain (models & DTOs)
- Infrastructure (EF Core, services)
- Tests (xUnit)
- Docker compose with SQL Server

# How to Build and Run Docker Image
1. Build the image
 - From your solution root run the command :-  docker build -t gacwmsapi -f Dockerfile .
	-t gacwmsapi gives your image a name.
2. Run the container
	 docker run -d -p 8080:80 --name gacwmsapi gacwmsapi
		Then open : http://localhost:8080/swagger
			You'll see your Swagger UI working inside Docker

# How to Run this image on another system
1. Export and move the image from local dev machie by using below command
	docker save gacwmsapi -o gacwmsapi.tar 
2. Copy the tar image file to other system, then load it
	docker load -i gacwmsapi.tar
3. Then run it the same way:
	docker run -d -p 8080:80 gacwmsapi

# How to Build and Run Docker Compose YML
1. set up Docker Compose so Api runs together with SQL Server in containers. This will give a self-contained environment — API + database, no manual setup needed.
2. Build and run the stack by running below command
	docker compose up --build
3. To Stop everything
	docker compose down
This stops and removes the containers (but keeps the data volume sql_data).
4. To also delete the volume:	
	docker compose down -v

