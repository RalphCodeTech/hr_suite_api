using Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Utilities;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Persistence
{
    public class Seed
    {
        public static async Task SeedData(DataContext context, UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            foreach (var role in SD.Roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }

            if (!context.CorporateEntities.Any())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[CorporateEntities] ON");

                    CorporateEntity entity = new()
                    {
                        Name = "CODE Technologies",
                        ImageUrl = "",
                        WfhPerWeek = 2,
                        ExchangeRate = 89500
                    };

                    context.CorporateEntities.Add(entity);
                    context.SaveChanges();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[CorporateEntities] OFF");
                }
            }


            if (!context.Sys_RequestType.Any())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Sys_RequestType] ON");

                    List<Sys_RequestType> requestTypes =
                    [
                        new Sys_RequestType {Id = 1, Name = "Annual Leave", Description = "Vacation credits are allotted to employees at the beginning of each calendar year (January 1st). Employees are not obliged to use their vacation credits in any given year but credits more than two years old are cancelled at the end of every calendar year"},
                        new Sys_RequestType {Id = 2, Name = "Sick Leave", Description = "Sick leaves are given based on a medical report when the absence exceeds two days. If the sick leave exceeds one month of absenteeism, the remainder of absence will be deducted from the annual leave or will be considered unpaid leave."},
                        new Sys_RequestType {Id = 3, Name = "Unpaid Leave", Description = "Employees can ask for an unpaid vacation for a maximum 1 month provided they get the approval of both the General Management and the Human Resource Department."},
                        new Sys_RequestType {Id = 4, Name = "Marriage Leave", Description = "Description Marriage"},
                        new Sys_RequestType {Id = 5, Name = "Maternity Leave", Description = "test"},
                        new Sys_RequestType {Id = 6, Name = "Paternity Leave", Description = "test"},
                        new Sys_RequestType {Id = 7, Name = "Bereavement Leave", Description = "test"},
                        new Sys_RequestType {Id = 8, Name = "Work From Home", Description = "test"},
                    ];

                    context.Sys_RequestType.AddRange(requestTypes);
                    context.SaveChanges();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Sys_RequestType] OFF");
                }

            }

            if (!context.Sys_Statuses.Any())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Sys_Statuses] ON");

                    List<Sys_Status> statusTypes =
                    [
                        new Sys_Status {Id = 1, Name = "Accepted"},
                        new Sys_Status {Id = 2, Name = "Pending"},
                        new Sys_Status {Id = 3, Name = "Rejected"},
                        new Sys_Status {Id = 4, Name = "Canceled"}
                    ];

                    context.Sys_Statuses.AddRange(statusTypes);
                    context.SaveChanges();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Sys_Statuses] OFF");
                }
            }

            if (!context.Sys_MediaTypes.Any())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Sys_MediaTypes] ON");

                    List<Sys_MediaType> mediaTypes =
                    [
                        new Sys_MediaType {Id = 1, Type = "pdf", MaxSize = 1000, Extension = ".pdf"},
                        new Sys_MediaType {Id = 2, Type = "png", MaxSize = 1000, Extension = ".png"},
                        new Sys_MediaType {Id = 3, Type = "jpeg", MaxSize = 1000, Extension = ".jpeg"},
                        new Sys_MediaType {Id = 4, Type = "jpg", MaxSize = 1000, Extension = ".jpg"},
                        new Sys_MediaType {Id = 5, Type = "mp4", MaxSize = 1000, Extension = ".mp4"}
                    ];

                    context.Sys_MediaTypes.AddRange(mediaTypes);
                    context.SaveChanges();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Sys_MediaTypes] OFF");
                }
            }

            if (!context.Departments.Any())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Departments] ON");

                    List<Department> departments =
                    [
                        new Department {Id = 1, Name = "Software Development"}
                    ];

                    context.Departments.AddRange(departments);
                    context.SaveChanges();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Departments] OFF");
                }
            }

            if (!context.Sys_AttachmentTypes.Any())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Sys_AttachmentTypes] ON");

                    List<Sys_AttachmentType> attachmentTypes =
                    [
                        new Sys_AttachmentType {Type = "AdditionalDocuments", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "Feed", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "Profile", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "CorporateDocument", Dimensions = null, ThumbnailDimensions = null}
                    ];

                    context.Sys_AttachmentTypes.AddRange(attachmentTypes);
                    context.SaveChanges();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[Sys_AttachmentTypes] OFF");
                }
            }

            if (!context.CorporateEntities.Any())
            {
                using var transaction = context.Database.BeginTransaction();
                try
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[CorporateEntities] ON");

                    CorporateEntity entity = new()
                    {
                        Name = "CODE Technologies",
                        ImageUrl = "",
                        WfhPerWeek = 2,
                        ExchangeRate = 89500
                    };

                    context.CorporateEntities.Add(entity);
                    context.SaveChanges();
                    await transaction.CommitAsync();
                }
                catch (Exception)
                {
                    transaction.Rollback();
                    throw;
                }
                finally
                {
                    _ = await context.Database.ExecuteSqlRawAsync("SET IDENTITY_INSERT [dbo].[CorporateEntities] OFF");
                }
            }
        }
    }
}