using Agriculture_System_V1_BLL.CurrentUserSystem;
using Agriculture_System_V1_BLL.DTOs;
using Agriculture_System_V1_BLL.Utils;
using Agriculture_System_V1_DAL.DTOs;
using Agriculture_System_V1_DAL.Executor;
using Agriculture_System_V1_DAL.Repositories;
using System;
using System.Collections.Generic;
using System.Text;

namespace Agriculture_System_V1_BLL.Services
{
    public class PersonService
    {
        private readonly PersonRepository _repo;
        private readonly AuditRepository _audit;
        private readonly CurrentUser _currentUser;

        public const string INSERT_PERMISSION = "PERSON_CREATE";
        public const string UPDATE_PERMISSION = "PERSON_UPDATE";
        public const string DELETE_PERMISSION = "PERSON_DELETE";
        public const string VIEW_PERMISSION = "PERSON_VIEW";

        public PersonService(
            PersonRepository repo,
            AuditRepository audit,
            CurrentUser currentUser)
        {
            _repo = repo;
            _audit = audit;
            _currentUser = currentUser;
        }

        // =========================
        // VALIDATION (DB INCLUDED)
        // =========================
        private ValidationResult ValidatePerson(DbExecutor db, PersonDto dto, bool isUpdate = false)
        {
            var result = new ValidationResult();

            // REQUIRED
            if (string.IsNullOrWhiteSpace(dto.FirstName))
                result.Add("First name is required");

            if (string.IsNullOrWhiteSpace(dto.LastName))
                result.Add("Last name is required");

            if (string.IsNullOrWhiteSpace(dto.Email))
                result.Add("Email is required");

            if (string.IsNullOrWhiteSpace(dto.Phone))
                result.Add("Phone is required");

            if (dto.CountryId <= 0)
                result.Add("Country is required");

            // FORMAT
            if (!string.IsNullOrWhiteSpace(dto.Email) &&
                !ValidationHelper.IsValidEmail(dto.Email))
            {
                result.Add("Invalid email format");
            }

            if (!string.IsNullOrWhiteSpace(dto.Phone) &&
                !ValidationHelper.IsValidPhone(dto.Phone))
            {
                result.Add("Invalid phone format");
            }

            var excludedId = isUpdate ? (int?)dto.PersonId : null;

            // UNIQUE CHECKS (DB)
            if (_repo.IsEmailExists(db, dto.Email, excludedId))
                result.Add("Email already exists");

            if (_repo.IsPhoneExists(db, dto.Phone, excludedId))
                result.Add("Phone already exists");

            return result;
        }

        // =========================
        // INSERT (DB REQUIRED)
        // =========================
        public Result<int> Insert(DbExecutor db, PersonModel model)
        {
            if (!_currentUser.HasPermission(INSERT_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<PersonModel, PersonDto>(model);

            var validation = ValidatePerson(db, dto, false);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var personId = _repo.Insert( dto);

            if (personId <= 0)
                return Result<int>.Failure("Failed to insert person");

            _audit.Insert(new AuditDto
            {
                TableName = "People",
                RecordId = personId,
                ActionType = "INSERT",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(personId);
        }

        // =========================
        // UPDATE (DB REQUIRED)
        // =========================
        public Result<int> Update(DbExecutor db, PersonModel model)
        {
            if (!_currentUser.HasPermission(UPDATE_PERMISSION))
                return Result<int>.Failure("Access denied");

            var dto = ReflectionMapper.Map<PersonModel, PersonDto>(model);

            var validation = ValidatePerson(db, dto, true);
            if (!validation.IsSuccess)
                return Result<int>.FromValidation(validation);

            var updated = _repo.Update( dto);

            if (updated <= 0)
                return Result<int>.Failure("Update failed or no changes");

            _audit.Insert(new AuditDto
            {
                TableName = "People",
                RecordId = model.PersonId,
                ActionType = "UPDATE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<int>.Success(updated);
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
                return Result<bool>.Failure("Person not found");

            _repo.Delete(id);

            _audit.Insert(new AuditDto
            {
                TableName = "People",
                RecordId = id,
                ActionType = "DELETE",
                ChangedByUserId = _currentUser.UserId
            });

            return Result<bool>.Success(true);
        }

        // =========================
        // GET BY ID
        // =========================
        public Result<PersonModel> GetById(int id)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<PersonModel>.Failure("Access denied");

            var dto = _repo.GetById(id);

            if (dto == null)
                return Result<PersonModel>.Failure("Person not found");

            return Result<PersonModel>.Success(
                ReflectionMapper.Map<PersonDto, PersonModel>(dto)
            );
        }

        // =========================
        // GET BY EMAIL
        // =========================
        public Result<PersonModel> GetByEmail(string email)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<PersonModel>.Failure("Access denied");

            var dto = _repo.GetByEmail(email);

            if (dto == null)
                return Result<PersonModel>.Failure("Person not found");

            return Result<PersonModel>.Success(
                ReflectionMapper.Map<PersonDto, PersonModel>(dto)
            );
        }

        // =========================
        // GET BY PHONE
        // =========================
        public Result<PersonModel> GetByPhone(string phone)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<PersonModel>.Failure("Access denied");

            var dto = _repo.GetByPhone(phone);

            if (dto == null)
                return Result<PersonModel>.Failure("Person not found");

            return Result<PersonModel>.Success(
                ReflectionMapper.Map<PersonDto, PersonModel>(dto)
            );
        }

        // =========================
        // GET ALL (PAGED)
        // =========================
        public Result<List<PersonModel>> GetAll(int page, int size)
        {
            if (!_currentUser.HasPermission(VIEW_PERMISSION))
                return Result<List<PersonModel>>.Failure("Access denied");

            var dtos = _repo.GetAll(page, size);

            return Result<List<PersonModel>>.Success(
                ReflectionMapper.MapList<PersonDto, PersonModel>(dtos)
            );
        }

        // =========================
        // EXISTS CHECKS (DB INCLUDED)
        // =========================
        public Result<bool> IsEmailExists(DbExecutor db, string email)
        {
            return Result<bool>.Success(
                _repo.IsEmailExists(db, email)
            );
        }

        public Result<bool> IsPhoneExists(DbExecutor db, string phone)
        {
            return Result<bool>.Success(
                _repo.IsPhoneExists(db, phone)
            );
        }
    }
}
