using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UdemyCarBooks.Application.Features.Mediator.Commands.ReviewCommands;

namespace UdemyCarBooks.Application.Validators.ReviewValidators
{
	public class UpdateReviewValidator:AbstractValidator<UpdateReviewCommand>
	{
		public UpdateReviewValidator()
		{
			RuleFor(p => p.CustomerName).NotEmpty().WithMessage("Lutfen musteri adini bos gecmeyiniz!");
			RuleFor(p => p.CustomerName).MinimumLength(5).WithMessage("Lutfen en az 5 karakter veri girisi yapiniz!");
			RuleFor(p => p.RaytingValue).NotEmpty().WithMessage("Lutfen puan degerini bos gecmeyiniz");
			RuleFor(p => p.Comment).NotEmpty().WithMessage("Lutfen yorum degerini bos gecmeyiniz");
			RuleFor(p => p.Comment).MinimumLength(50).WithMessage("Lutfen yorum kismina en az 50 karakter veri girisi yapiniz");
			RuleFor(p => p.Comment).MinimumLength(500).WithMessage("Lutfen yorum kismina en fazla 500 karakter veri girisi yapiniz");
			RuleFor(p => p.CustomerImage).NotEmpty().WithMessage("Lutfen musteri resmini bos gecmeyiniz!").MinimumLength(10).WithMessage("Lutfen en az 10 karakter uzunlugunda veri girisi yapiniz!").MaximumLength(200).WithMessage("Lutfen en fazla 200 karakter uzunlugunda veri girisi yapiniz!");
		}
	}
}
