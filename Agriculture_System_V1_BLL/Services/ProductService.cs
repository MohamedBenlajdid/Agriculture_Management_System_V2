using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Utils;
using Agriculture_System_V1_DAL.DTOs;
using Agriculture_System_V1_DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Services
{
    public class ProductService
    {
        private readonly ProductRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        // =========================
        // PERMISSIONS
        // =========================
        public const string INSERT_PERMISSION = "PRODUCT_CREATE";
        public const string UPDATE_PERMISSION = "PRODUCT_UPDATE";
        public const string DELETE_PERMISSION = "PRODUCT_DELETE";
        public const string VIEW_PERMISSION = "PRODUCT_VIEW";

        public ProductService(
            ProductRepository repo,
            AuditRepository audit,
            CurrentUser currentUser)
        {
            _repo = repo;
            _audit = audit;
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION
        // =========================
        private ValidationResult Validate(ProductDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            if (dto.TenantId <= 0)
                result.Add("Tenant is required");

            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Product name is required");

            if (string.IsNullOrWhiteSpace(dto.Unit))
                result.Add("Unit is required");

            // UNIQUE NAME
            var excludedId = isUpdate ? (int?)dto.ProductId : null;

            if (_repo.IsNameExists(dto.Name, dto.TenantId, excludedId))
                result.Add("Product name already exists");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(ProductModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<ProductModel, ProductDto>(model);

            var validation = Validate(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Product",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<int> Update(ProductModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<ProductModel, ProductDto>(model);

            var validation = Validate(dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var rows = _repo.Update(dto);

            if (rows <= 0)
                return Result<int>.Failure("Update failed (concurrency conflict)");

            _audit.Insert(new AuditDto
            {
                TableName = "Product",
                RecordId = model.ProductId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(rows);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int id, int tenantId)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(id, tenantId);
            if (existing == null)
                return Result<bool>.Failure("Product not found");

            _repo.Delete(id, tenantId);

            _audit.Insert(new AuditDto
            {
                TableName = "Product",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<ProductModel> GetById(int id, int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<ProductModel>.Failure("Access denied");

            var dto = _repo.GetById(id, tenantId);

            if (dto == null)
                return Result<ProductModel>.Failure("Product not found");

            var model = ReflectionMapper.Map<ProductDto, ProductModel>(dto);

            return Result<ProductModel>.Success(model);
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<ProductModel>> GetAll(int tenantId)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<ProductModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(tenantId);

            var models = ReflectionMapper.MapList<ProductDto, ProductModel>(dtos);

            return Result<List<ProductModel>>.Success(models);
        }

        // =========================
        // GET BY NAME
        // =========================
        public Result<ProductModel> GetByName(int tenantId, string name)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<ProductModel>.Failure("Access denied");

            var dto = _repo.GetByName(tenantId, name);

            if (dto == null)
                return Result<ProductModel>.Failure("Product not found");

            var model = ReflectionMapper.Map<ProductDto, ProductModel>(dto);

            return Result<ProductModel>.Success(model);
        }

        // =========================
        // EXISTS
        // =========================
        public Result<bool> IsNameExists(int tenantId, string name)
        {
            return Result<bool>.Success(_repo.IsNameExists(name, tenantId));
        }

    } 

}
