-include .env
REST_PORT ?= 8000
RPC_PORT ?= 8001
export Kestrel__Endpoints__Http__Url ?= http://+:$(REST_PORT)
export Kestrel__Endpoints__Grpc__Url ?= http://+:$(RPC_PORT)
export Kestrel__Endpoints__Grpc__Protocols ?= Http2
export

watch:
	dotnet watch run --project src/API
server:
	dotnet run --project src/API
migration:
	@if [ -z "$(Name)" ]; then \
		echo "Usage: make migration Name=InitDB"; \
		exit 1; \
	fi
	dotnet ef migrations add $(Name) \
		--project src/Infra \
		--startup-project src/API \
		--output-dir Database/Migrations
migrate:
	dotnet ef database update --project src/Infra --startup-project src/API
