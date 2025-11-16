using System;
using System.Collections.Generic;
using System.Data;
using System.Threading.Tasks;
using DynamicFormBuilder.Web.Models.Domain;
using DynamicFormBuilder.Web.Models.ViewModels;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;

namespace DynamicFormBuilder.Web.Services;

public class FormService : IFormService
{
    private readonly string _connectionString;

    public FormService(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException("Connection string 'DefaultConnection' was not found.");
    }

    public async Task<int> CreateFormAsync(FormBuilderRequest request)
    {
        if (request.Fields is null || request.Fields.Count == 0)
        {
            throw new ArgumentException("At least one dropdown field is required.", nameof(request));
        }

        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();
    await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync();

        try
        {
            var formId = await InsertFormAsync(connection, transaction, request.Title);
            var order = 1;
            foreach (var field in request.Fields)
            {
                await InsertFormFieldAsync(connection, transaction, formId, field, order++);
            }

            await transaction.CommitAsync();
            return formId;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }

    public async Task<FormModel?> GetFormAsync(int formId)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        FormModel? form = null;

        await using (var formCommand = new SqlCommand("spForms_GetById", connection))
        {
            formCommand.CommandType = CommandType.StoredProcedure;
            formCommand.Parameters.Add(new SqlParameter("@FormId", SqlDbType.Int) { Value = formId });

            using var reader = await formCommand.ExecuteReaderAsync();
            if (await reader.ReadAsync())
            {
                form = new FormModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("FormId")),
                    Title = reader.GetString(reader.GetOrdinal("Title")),
                    CreatedOn = reader.GetDateTime(reader.GetOrdinal("CreatedOn"))
                };
            }
        }

        if (form is null)
        {
            return null;
        }

        await using (var fieldsCommand = new SqlCommand("spFormFields_GetByFormId", connection))
        {
            fieldsCommand.CommandType = CommandType.StoredProcedure;
            fieldsCommand.Parameters.Add(new SqlParameter("@FormId", SqlDbType.Int) { Value = formId });

            using var reader = await fieldsCommand.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var field = new FormFieldModel
                {
                    Id = reader.GetInt32(reader.GetOrdinal("FieldId")),
                    FormId = formId,
                    Label = reader.GetString(reader.GetOrdinal("Label")),
                    IsRequired = reader.GetBoolean(reader.GetOrdinal("IsRequired")),
                    SelectedOptionId = reader.IsDBNull(reader.GetOrdinal("SelectedOptionId"))
                        ? null
                        : reader.GetInt32(reader.GetOrdinal("SelectedOptionId")),
                    DisplayOrder = reader.GetInt32(reader.GetOrdinal("DisplayOrder"))
                };

                if (!reader.IsDBNull(reader.GetOrdinal("OptionId")))
                {
                    field.SelectedOption = new DropdownOption
                    {
                        Id = reader.GetInt32(reader.GetOrdinal("OptionId")),
                        Label = reader.GetString(reader.GetOrdinal("OptionLabel")),
                        Value = reader.GetString(reader.GetOrdinal("OptionValue"))
                    };
                }

                form.Fields.Add(field);
            }
        }

        return form;
    }

    public async Task<PagedResult<FormListItem>> GetFormsAsync(DataTableRequest request)
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand("spForms_GetPaged", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        var pageSize = request.Length <= 0 ? 10 : request.Length;
        var pageNumber = (request.Start / pageSize) + 1;

        command.Parameters.Add(new SqlParameter("@PageNumber", SqlDbType.Int) { Value = pageNumber });
        command.Parameters.Add(new SqlParameter("@PageSize", SqlDbType.Int) { Value = pageSize });
        command.Parameters.Add(new SqlParameter("@SearchTerm", SqlDbType.NVarChar, 200)
        {
            Value = string.IsNullOrWhiteSpace(request.SearchTerm) ? DBNull.Value : request.SearchTerm
        });

        var items = new List<FormListItem>();
        var totalCount = 0;
        var filteredCount = 0;

        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            items.Add(new FormListItem
            {
                Id = reader.GetInt32(reader.GetOrdinal("FormId")),
                Title = reader.GetString(reader.GetOrdinal("Title")),
                CreatedOn = reader.GetDateTime(reader.GetOrdinal("CreatedOn"))
            });
        }

        if (await reader.NextResultAsync() && await reader.ReadAsync())
        {
            totalCount = reader.GetInt32(0);
        }

        if (await reader.NextResultAsync() && await reader.ReadAsync())
        {
            filteredCount = reader.GetInt32(0);
        }
        else
        {
            filteredCount = totalCount == 0 ? items.Count : totalCount;
        }

        return new PagedResult<FormListItem>
        {
            Items = items,
            TotalCount = totalCount,
            FilteredCount = filteredCount
        };
    }

    public async Task<IReadOnlyList<DropdownOption>> GetDropdownOptionsAsync()
    {
        await using var connection = new SqlConnection(_connectionString);
        await connection.OpenAsync();

        await using var command = new SqlCommand("spDropdownOptions_GetAll", connection)
        {
            CommandType = CommandType.StoredProcedure
        };

        var options = new List<DropdownOption>();
        using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            options.Add(new DropdownOption
            {
                Id = reader.GetInt32(reader.GetOrdinal("OptionId")),
                Label = reader.GetString(reader.GetOrdinal("OptionLabel")),
                Value = reader.GetString(reader.GetOrdinal("OptionValue"))
            });
        }

        return options;
    }

    private static async Task<int> InsertFormAsync(SqlConnection connection, SqlTransaction transaction, string title)
    {
        await using var command = new SqlCommand("spForms_Create", connection, transaction)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@Title", SqlDbType.NVarChar, 200) { Value = title });
        var idParameter = new SqlParameter("@FormId", SqlDbType.Int)
        {
            Direction = ParameterDirection.Output
        };
        command.Parameters.Add(idParameter);

        await command.ExecuteNonQueryAsync();
        return (int)idParameter.Value;
    }

    private static async Task InsertFormFieldAsync(SqlConnection connection, SqlTransaction transaction, int formId, DropdownFieldRequest field, int displayOrder)
    {
        await using var command = new SqlCommand("spFormFields_Create", connection, transaction)
        {
            CommandType = CommandType.StoredProcedure
        };

        command.Parameters.Add(new SqlParameter("@FormId", SqlDbType.Int) { Value = formId });
        command.Parameters.Add(new SqlParameter("@Label", SqlDbType.NVarChar, 200) { Value = field.Label });
        command.Parameters.Add(new SqlParameter("@IsRequired", SqlDbType.Bit) { Value = field.IsRequired });
        command.Parameters.Add(new SqlParameter("@DisplayOrder", SqlDbType.Int) { Value = displayOrder });
        command.Parameters.Add(new SqlParameter("@SelectedOptionId", SqlDbType.Int)
        {
            Value = field.SelectedOptionId ?? (object)DBNull.Value
        });

        await command.ExecuteNonQueryAsync();
    }
}
