# product-management-api-34321-34348

Product Management API (ASP.NET Core 8, Minimal API)

- Base URL: http://localhost:3001
- OpenAPI/Swagger UI: http://localhost:3001/docs
- OpenAPI JSON: http://localhost:3001/openapi.json

Endpoints
- GET /products
- GET /products/{id}
- POST /products
- PUT /products/{id}
- DELETE /products/{id}

Model
- Product: { id: int, name: string, price: decimal, quantity: int }

HTTP Status Codes
- 200 OK: Successful retrieval
- 201 Created: On create, includes Location header to new resource
- 204 No Content: Successful update/delete with no body
- 400 Bad Request: Validation errors
- 404 Not Found: Resource not found

Curl Examples
1) List products
curl -s http://localhost:3001/products | jq .

2) Get product by id
curl -s http://localhost:3001/products/1 | jq .

3) Create product
curl -i -X POST http://localhost:3001/products \
  -H "Content-Type: application/json" \
  -d '{ "name": "New Item", "price": 19.99, "quantity": 5 }'

4) Update product
curl -i -X PUT http://localhost:3001/products/1 \
  -H "Content-Type: application/json" \
  -d '{ "name": "Updated Item", "price": 15.00, "quantity": 3 }'

5) Delete product
curl -i -X DELETE http://localhost:3001/products/1

Health Check
- GET /
curl -s http://localhost:3001/ | jq .
