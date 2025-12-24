using FluentValidation;
using SchoolRooms.Entities.DTOs.FloorDTOs;

namespace SchoolRooms.Validators.Floor
{
    public class CreateFloorValidators:AbstractValidator<CreateFloorDto>
    {
        public CreateFloorValidators()
        {
            RuleFor(f=>f.Name)
                .NotEmpty().WithMessage("bos ola bilmez ")
                .NotNull().WithMessage("null ola bilmez ")
                .MinimumLength(1).WithMessage("min 1 simvol  olmalidir")
                .MaximumLength(100).WithMessage("max 100 simvol ola biler");
            RuleFor(f=>f.Description)
                .NotEmpty().WithMessage("bos ola bilmez ")
                .NotNull().WithMessage("null ola bilmez ")
                .MinimumLength(1).WithMessage("min 1 simvol olmalidir")
                .MaximumLength(250).WithMessage("max 250 ola biler");
        }
    }
}
