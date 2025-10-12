using Application.Core;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Persistence;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace Application.Portal.Payslip
{
    public class GeneratePayslipPdf
    {
        public class Query : IRequest<Result<byte[]>>
        {
            public int PayslipId { get; set; }
        }

        public class Handler : IRequestHandler<Query, Result<byte[]>>
        {
            private readonly DataContext _context;
            public Handler(DataContext dataContext)
            {
                _context = dataContext;

                // Configure QuestPDF license
                QuestPDF.Settings.License = LicenseType.Community;
            }

            public async Task<Result<byte[]>> Handle(Query request, CancellationToken cancellationToken)
            {
                var statement = await _context.SalaryStatements
                    .Include(x => x.AppUser)
                    .Where(x => x.Id == request.PayslipId)
                    .Select(x => new
                    {
                        x.Id,
                        EmployeeName = x.AppUser!.FirstName + " " + x.AppUser.LastName,
                        x.Date,
                        x.SalaryLBP,
                        x.SalaryUSD,
                        x.Transportation,
                        x.ExpenseLivingConditions,
                        x.FamilyAllownces,
                        x.IncomeTax,
                        x.NSSF
                    })
                    .FirstOrDefaultAsync(cancellationToken: cancellationToken);

                if (statement == null)
                {
                    return Result<byte[]>.Failure("Payslip not found.");
                }

                // Calculate totals
                var grossSalary = statement.SalaryLBP + statement.Transportation +
                                statement.ExpenseLivingConditions + statement.FamilyAllownces;
                var deductions = statement.IncomeTax + statement.NSSF;
                var netSalary = grossSalary - deductions;

                // Generate PDF using QuestPDF
                var pdfBytes = Document.Create(container =>
                {
                    container.Page(page =>
                    {
                        page.Size(PageSizes.A4);
                        page.Margin(50);
                        page.DefaultTextStyle(x => x.FontSize(11));

                        page.Header()
                            .Column(column =>
                            {
                                column.Item().AlignCenter().Text("CODE Technologies").FontSize(24).Bold().FontColor(Colors.Blue.Medium);
                                column.Item().AlignCenter().Text($"Payslip for {statement.Date:MMMM yyyy}").FontSize(16).SemiBold();
                                column.Item().PaddingVertical(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                            });

                        page.Content()
                            .PaddingVertical(10)
                            .Column(column =>
                            {
                                // Employee Information
                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().Column(col =>
                                    {
                                        col.Item().Text("Employee:").Bold();
                                        col.Item().Text(statement.EmployeeName);
                                    });
                                    row.RelativeItem().Column(col =>
                                    {
                                        col.Item().AlignRight().Text("Payslip ID:").Bold();
                                        col.Item().AlignRight().Text($"#{statement.Id}");
                                    });
                                });

                                column.Item().PaddingVertical(5);

                                column.Item().Row(row =>
                                {
                                    row.RelativeItem().Column(col =>
                                    {
                                        col.Item().Text("Period:").Bold();
                                        col.Item().Text(statement.Date.ToString("MMMM yyyy"));
                                    });
                                });

                                column.Item().PaddingVertical(15);

                                // Earnings Table
                                column.Item().Text("Earnings").FontSize(14).Bold();
                                column.Item().PaddingVertical(5);
                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(3);
                                        columns.RelativeColumn(2);
                                        columns.RelativeColumn(2);
                                    });

                                    // Header
                                    table.Header(header =>
                                    {
                                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Description").FontColor(Colors.White).Bold();
                                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Amount (LBP)").FontColor(Colors.White).Bold();
                                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Amount (USD)").FontColor(Colors.White).Bold();
                                    });

                                    // Rows
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("Base Salary");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{statement.SalaryLBP:N0}");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"${statement.SalaryUSD:N2}");

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("Transportation Allowance");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{statement.Transportation:N0}");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("-");

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("Living Conditions Allowance");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{statement.ExpenseLivingConditions:N0}");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("-");

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("Family Allowances");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{statement.FamilyAllownces:N0}");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("-");

                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Gross Salary").Bold();
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text($"{grossSalary:N0}").Bold();
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("-");
                                });

                                column.Item().PaddingVertical(15);

                                // Deductions Table
                                column.Item().Text("Deductions").FontSize(14).Bold();
                                column.Item().PaddingVertical(5);
                                column.Item().Table(table =>
                                {
                                    table.ColumnsDefinition(columns =>
                                    {
                                        columns.RelativeColumn(3);
                                        columns.RelativeColumn(2);
                                    });

                                    // Header
                                    table.Header(header =>
                                    {
                                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Description").FontColor(Colors.White).Bold();
                                        header.Cell().Background(Colors.Blue.Medium).Padding(5).Text("Amount (LBP)").FontColor(Colors.White).Bold();
                                    });

                                    // Rows
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("Income Tax");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{statement.IncomeTax:N0}");

                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text("NSSF");
                                    table.Cell().BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(5).Text($"{statement.NSSF:N0}");

                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text("Total Deductions").Bold();
                                    table.Cell().Background(Colors.Grey.Lighten3).Padding(5).Text($"{deductions:N0}").Bold();
                                });

                                column.Item().PaddingVertical(15);

                                // Net Salary
                                column.Item().BorderTop(2).BorderColor(Colors.Blue.Medium).PaddingVertical(10).Row(row =>
                                {
                                    row.RelativeItem().Text("Net Salary:").FontSize(16).Bold().FontColor(Colors.Blue.Medium);
                                    row.RelativeItem().AlignRight().Text($"{netSalary:N0} USD").FontSize(16).Bold().FontColor(Colors.Blue.Medium);
                                });
                            });

                        page.Footer()
                            .AlignCenter()
                            .Column(column =>
                            {
                                column.Item().PaddingTop(10).LineHorizontal(1).LineColor(Colors.Grey.Lighten2);
                                column.Item().PaddingTop(5).Text("This is a computer-generated payslip and does not require a signature.").FontSize(9).FontColor(Colors.Grey.Medium);
                                column.Item().Text($"Generated on: {DateTime.Now:yyyy-MM-dd HH:mm:ss}").FontSize(9).FontColor(Colors.Grey.Medium);
                            });
                    });
                }).GeneratePdf();

                return Result<byte[]>.Success(pdfBytes);
            }
        }
    }
}
