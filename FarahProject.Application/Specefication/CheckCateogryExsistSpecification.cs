using FarahProject.Domain.contract;
using FarahProject.infrastructure.Configutations;
using System;
using System.Collections.Generic;
using System.Text;

namespace FarahProject.Application.Specefication
{
    public class CheckCateogryExsistSpecification : BaseSpecification<Category>
    {
        public CheckCateogryExsistSpecification(string categoryName) : base(c => c.Name.ToLower() == categoryName.ToLower())
        {
                    
        }
    }
}
