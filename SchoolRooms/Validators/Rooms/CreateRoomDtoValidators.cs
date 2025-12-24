using FluentValidation;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SchoolRooms.Entities.DTOs.RoomDTOs;

namespace SchoolRooms.Validators.Rooms
{
    public class CreateRoomDtoValidators : AbstractValidator<CreateRoomDto>
    {
        public CreateRoomDtoValidators()
        {
            RuleFor(r => r.No)
                .NotEmpty().WithMessage("bos ola bilmez ")
                .NotNull().WithMessage("null ola bilmez ")
                .MinimumLength(1).WithMessage("min 1 olmalidir")
                .MaximumLength(50).WithMessage("max 50 ola biler");
            RuleFor(r => r.Description)
                .NotEmpty().WithMessage("bos ola bilmez ")
                .NotNull().WithMessage("null ola bilmez ")
                .MinimumLength(1).WithMessage("min 1 olmalidir")
                .MaximumLength(50).WithMessage("max 50 ola biler");
            RuleFor(r => r.FloorId)
                .NotEmpty().WithMessage("bos ola bilmez ")
                .NotNull().WithMessage("null ola bilmez ");
        }
    }
}
