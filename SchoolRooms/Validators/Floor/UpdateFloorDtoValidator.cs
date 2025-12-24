using FluentValidation;
using SchoolRooms.Entities.DTOs.FloorDTOs;

namespace SchoolRooms.Validators.Floor
{
    public class UpdateFloorDtoValidator : AbstractValidator<UpdateFloorDto>
    {
        public UpdateFloorDtoValidator()
        {
            RuleFor(f => f.Name)
                .NotEmpty().WithMessage("bos ola bilmez ")
                 .NotNull().WithMessage("null ola bilmez ")
                 .MinimumLength(1).WithMessage("min 1 olmalidir")
                 .MaximumLength(100).WithMessage("max 100 ola biler");
            RuleFor(f => f.Description)
                .NotEmpty().WithMessage("bos ola bilmez ")
                .NotNull().WithMessage("null ola bilmez ")
                .MinimumLength(1).WithMessage("min 1 olmalidir")
                .MaximumLength(250).WithMessage("max 250 ola biler");
                //.Must(StartWith).WithMessage("A ile baslamalidir");
        }
        //public bool StartWith(string name)
        //{
        //    return StartWith("A");
        //}
    }
}
