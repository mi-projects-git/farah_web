using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.Dtos
{
    public class ReviewRequestDto
    {
        public string ReviewText { get; set; } =default!;
        public Guid productId { get; set; }

    }
    public class EditReviewRequestDto
    {
        public string ReviewText { get; set; } = string.Empty;
    }

    public class ReviewResponseDto
    {
        public Guid ReviewID { get; set; }
        public string ReviewText { get; set; } = default!;
        public Guid productId { get; set; }
        public string userId { get; set; }

    }
}
