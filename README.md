# Product Repository

A simple in-memory product management system with basic operations for adding, updating, and retrieving products. Includes test coverage for core functionality.

## Key Components
- **Models**: `Product` (core product entity)
- **Interfaces**: `IProductRepository` (repository contract)
- **Implementations**: `InMemoryProductRepository` (tested implementation)
- **Tests**: `ProductRepository.Tests` (xUnit test project)

## Functionality
- Add new products to repository
- Retrieve products by identifier or inventory code
- Update existing product information
- Handle product not found scenarios
- Execute basic CRUD operations against in-memory data store

## Usage
1. Instantiate `InMemoryProductRepository` with initial product list
2. Use repository methods to manage product inventory
3. Run unit tests to verify repository behavior
4. Extend with persistence layers or additional operations