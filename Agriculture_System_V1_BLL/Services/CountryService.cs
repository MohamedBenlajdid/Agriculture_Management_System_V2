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
    public class CountryService
    {
        private readonly CountryRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string INSERT_PERMISSION = "COUNTRY_CREATE";
        public const string UPDATE_PERMISSION = "COUNTRY_UPDATE";
        public const string DELETE_PERMISSION = "COUNTRY_DELETE";
        public const string VIEW_PERMISSION = "COUNTRY_VIEW";

        public CountryService(
            CountryRepository repo,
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
        private ValidationResult ValidateCountry(CountryDto dto, bool isUpdate)
        {
            var result = new ValidationResult();

            // REQUIRED
            if (string.IsNullOrWhiteSpace(dto.Name))
                result.Add("Country name is required");

            if (string.IsNullOrWhiteSpace(dto.Code))
                result.Add("Country code is required");

            // NORMALIZATION
            dto.Code = dto.Code?.Trim().ToUpper();

            // UNIQUE
            var excludedId = isUpdate ? (int?)dto.CountryId : null;

            if (_repo.IsCodeExists(dto.Code, excludedId))
                result.Add("Country code already exists");

            return result;
        }

        // =========================
        // INSERT
        // =========================
        public Result<int> Insert(CountryModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<CountryModel, CountryDto>(model);

            var validation = ValidateCountry(dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var id = _repo.Insert(dto);

            if (id <= 0)
                return Result<int>.Failure("Insert failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Countries",
                RecordId = id,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(id);
        }

        // =========================
        // UPDATE
        // =========================
        public Result<bool> Update(CountryModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var dto = ReflectionMapper.Map<CountryModel, CountryDto>(model);

            var validation = ValidateCountry(dto, true);
            if (!validation.IsSuccess)
                return Result<bool>.FromValidation(validation);

            var affected = _repo.Update(dto);

            if (affected <= 0)
                return Result<bool>.Failure("Update failed");

            _audit.Insert(new AuditDto
            {
                TableName = "Countries",
                RecordId = model.CountryId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // DELETE
        // =========================
        public Result<bool> Delete(int id)
        {
            if (!_currentUser.HasPermission(DELETE_PERMISSION))
                return Result<bool>.Failure("Access denied");

            var existing = _repo.GetById(id);
            if (existing == null)
                return Result<bool>.Failure("Country not found");

            _repo.Delete(id);

            _audit.Insert(new AuditDto
            {
                TableName = "Countries",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<CountryModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<CountryModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<CountryModel>.Failure("Country not found");

            return Result<CountryModel>.Success(
                ReflectionMapper.Map<CountryDto, CountryModel>(dto)
            );
        }

        // =========================
        // GET ALL
        // =========================
        public Result<List<CountryModel>> GetAll(int page, int size)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result < List<CountryModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(page, size);

            return Result<List<CountryModel>>.Success(
                ReflectionMapper.MapList<CountryDto, CountryModel>(dtos)
            );
        }

        // =========================
        // GET ACTIVE (COMBOBOX)
        // =========================
        public Result<List<CountryModel>> GetAllActive()
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result < List<CountryModel>>.Failure("Access denied");

            var dtos = _repo.GetAllActive();

            return Result<List<CountryModel>>.Success(
                ReflectionMapper.MapList<CountryDto, CountryModel>(dtos)
            );
        }

        // =========================
        // GET BY CODE
        // =========================
        public Result<CountryModel> GetByCode(string code)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<CountryModel>.Failure("Access denied");

            var dto = _repo.GetByCode(code);

            if (dto == null)
                return Result<CountryModel>.Failure("Country not found");

            return Result<CountryModel>.Success(
                ReflectionMapper.Map<CountryDto, CountryModel>(dto)
            );
        }

        // =========================
        // EXISTS
        // =========================
        public Result<bool> IsCodeExists(string code)
        {
            return Result<bool>.Success(_repo.IsCodeExists(code));
        }
    }
}
