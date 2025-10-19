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
                    new Sys_RequestType
                    {
                        Id = 1,
                        Name = "Annual Leave",
                        Description = "Vacation credits are allotted to employees at the beginning of each calendar year (January 1st). Employees are encouraged to plan their vacations in advance. Unused vacation credits may be carried over for up to two years, after which they will be forfeited."
                    },
                    new Sys_RequestType
                    {
                        Id = 2,
                        Name = "Sick Leave",
                        Description = "Sick leave is granted to employees based on a valid medical report. Absences exceeding two consecutive days require submission of a medical certificate. If the sick leave period exceeds one month, the additional days will be deducted from the employee’s annual leave balance or considered unpaid."
                    },
                    new Sys_RequestType
                    {
                        Id = 3,
                        Name = "Unpaid Leave",
                        Description = "Employees may request unpaid leave for personal or family reasons for a maximum duration of one month, subject to prior approval from both the General Management and the Human Resources Department."
                    },
                    new Sys_RequestType
                    {
                        Id = 4,
                        Name = "Marriage Leave",
                        Description = "Employees who are getting married are entitled to a special paid leave to celebrate their marriage. The duration and eligibility are determined according to company policy."
                    },
                    new Sys_RequestType
                    {
                        Id = 5,
                        Name = "Maternity Leave",
                        Description = "Female employees are entitled to maternity leave as per labor laws. The leave period covers pre- and post-delivery days, allowing sufficient time for recovery and care of the newborn."
                    },
                    new Sys_RequestType
                    {
                        Id = 6,
                        Name = "Paternity Leave",
                        Description = "Male employees are entitled to paternity leave upon the birth of their child. This leave enables the employee to support their partner and participate in the care of the newborn."
                    },
                    new Sys_RequestType
                    {
                        Id = 7,
                        Name = "Bereavement Leave",
                        Description = "Bereavement leave is granted to employees in the unfortunate event of the death of an immediate family member. The number of leave days depends on the relationship to the deceased."
                    },
                    new Sys_RequestType
                    {
                        Id = 8,
                        Name = "Work From Home",
                        Description = "Employees may request to work from home on specific days, subject to managerial approval. Work-from-home arrangements are based on role suitability and business needs."
                    },
                    new Sys_RequestType
                    {
                        Id = 9,
                        Name = "Business Trip",
                        Description = "Business trip leave is granted when an employee is required to travel for official company duties such as meetings, training, or conferences. All travel must be pre-approved by management."
                    },
                    new Sys_RequestType
                    {
                        Id = 10,
                        Name = "Educational",
                        Description = "Employees pursuing higher education or attending professional training programs may apply for educational leave. Approval depends on the relevance of the program to the employee’s role and organizational goals."
                    },
                    new Sys_RequestType
                    {
                        Id = 11,
                        Name = "Wedding",
                        Description = "Employees who are getting married are entitled to seven (7) consecutive calendar days of paid leave for their own wedding. This leave must be taken within one month of the wedding date and approved in advance."
                    },
                    new Sys_RequestType
                    {
                        Id = 12,
                        Name = "NSSF Statement",
                        Description = "Employees may request an official NSSF statement for administrative or personal purposes. This request will be processed through the HR department."
                    },
                    new Sys_RequestType
                    {
                        Id = 13,
                        Name = "Attestation",
                        Description = "Employees can request an attestation letter (e.g., employment, salary, or experience) issued by the HR department for official documentation needs."
                    }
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
                        new Sys_Status {Id = 4, Name = "Canceled"},
                        new Sys_Status {Id = 5, Name = "NoDecision"}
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
                        new Sys_MediaType { Id = 1,  Type = "pdf",  MaxSize = 1000, Extension = ".pdf"  },
                        new Sys_MediaType { Id = 2,  Type = "png",  MaxSize = 1000, Extension = ".png"  },
                        new Sys_MediaType { Id = 3,  Type = "jpeg", MaxSize = 1000, Extension = ".jpeg" },
                        new Sys_MediaType { Id = 4,  Type = "jpg",  MaxSize = 1000, Extension = ".jpg"  },
                        new Sys_MediaType { Id = 5,  Type = "mp4",  MaxSize = 1000, Extension = ".mp4"  },
                        new Sys_MediaType { Id = 6,  Type = "gif",  MaxSize = 1000, Extension = ".gif"  },
                        new Sys_MediaType { Id = 7,  Type = "webp", MaxSize = 1000, Extension = ".webp" },
                        new Sys_MediaType { Id = 8,  Type = "mov",  MaxSize = 1000, Extension = ".mov"  },
                        new Sys_MediaType { Id = 9,  Type = "avi",  MaxSize = 1000, Extension = ".avi"  },
                        new Sys_MediaType { Id = 10, Type = "mkv",  MaxSize = 1000, Extension = ".mkv"  },
                        new Sys_MediaType { Id = 11, Type = "webm", MaxSize = 1000, Extension = ".webm" },
                        new Sys_MediaType { Id = 12, Type = "docx", MaxSize = 1000, Extension = ".docx" },
                        new Sys_MediaType { Id = 13, Type = "xlsx", MaxSize = 1000, Extension = ".xlsx" },
                        new Sys_MediaType { Id = 14, Type = "pptx", MaxSize = 1000, Extension = ".pptx" },
                        new Sys_MediaType { Id = 15, Type = "txt",  MaxSize = 1000, Extension = ".txt"  }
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
                        new Sys_AttachmentType {Type = "Handbook", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "Procedure", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "CV", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "JobDescription", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "Boost", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "Degrees", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "Certificates", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "ID", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "Passport", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "Agreement", Dimensions = null, ThumbnailDimensions = null},
                        new Sys_AttachmentType {Type = "NDA", Dimensions = null, ThumbnailDimensions = null},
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