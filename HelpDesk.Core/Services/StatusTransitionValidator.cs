using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HelpDesk.Core.Models;

namespace HelpDesk.Core.Services;

public class StatusTransitionValidator
{
    //метод проверяет, можно ли перейти из статуса from в статус to
    public bool IsTransitionAllowed(Status from, Status to)
    {
        //из Closed и Cancelled нельзя переходить никуда
        if (from == Status.Closed)
        {
            return false;
        }
        if (from == Status.Cancelled)
        {
            return false;
        }

        //нельзя перевести заявку в тот же самый статус
        if (from == to)
        {
            return false;
        }

        //проверяем переходы для каждого статуса
        if (from == Status.New)
        {
            //из New можно только в InProgress или Cancelled
            if (to == Status.InProgress || to == Status.Cancelled)
            {
                return true;
            }
            return false;
        }

        if (from == Status.InProgress)
        {
            //из InProgress можно в Resolved или Cancelled
            if (to == Status.Resolved || to == Status.Cancelled)
            {
                return true;
            }
            return false;
        }

        if (from == Status.Resolved)
        {
            //из Resolved можно только в Closed
            if (to == Status.Closed)
            {
                return true;
            }
            return false;
        }

        //во всех остальных случаях запрещаем
        return false;
    }
}
