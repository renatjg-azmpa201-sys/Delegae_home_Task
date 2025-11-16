using System;
using System.Collections.Generic;

namespace DelegateHome.Services
{
    internal interface IBaseService<T>
    {
        List<T> GetAll();
        T GetById(int id, Func<T, bool> predicate);
        void Delete(int id, Func<T, bool> predicate);
        List<T> Search(Func<T, bool> predicate);
        void Add(T item);
    }
}
