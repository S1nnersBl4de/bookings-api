using Bookings.DTOs.Bookings;
using FluentValidation;


namespace Bookings.Validators.Bookings;





public class CreateBookingDtoValidator : AbstractValidator<CreateBookingDto>
{
    public CreateBookingDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(100);

        RuleFor(x => x.StartTime)
            .GreaterThan(DateTime.UtcNow)
            .WithMessage("Start time must be in the future.");

        RuleFor(x => x.EndTime)
           .GreaterThan(x => x.StartTime)
           .WithMessage("End time must be after start time.");
    }

}
