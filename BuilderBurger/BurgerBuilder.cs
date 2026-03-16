using Restaurant.DBCon;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Restaurant.BuilderBurger;

namespace Restaurant.BuilderBurger
{
    public class BurgerBuilder : IBurgerBuilder
    {
        private Burgers _burger;

        public BurgerBuilder()
        {
            _burger = new Burgers();
        }
        public Burgers GetBurgers()
        {
            throw new NotImplementedException();
        }

        IBurgerBuilder IBurgerBuilder.AddBacon()
        {
            throw new NotImplementedException();
            _burger.Bacon = true;
            return this;
        }

        IBurgerBuilder IBurgerBuilder.AddCheese()
        {
            throw new NotImplementedException();
            _burger.Cheese = true;
            return this;
        }

        IBurgerBuilder IBurgerBuilder.AddLetuce()
        {
            throw new NotImplementedException();
            _burger.Letuce = true;
            return this;
        }

        IBurgerBuilder IBurgerBuilder.AddPickles()
        {
            throw new NotImplementedException();
            _burger.Pickles = true;
            return this;
        }

        IBurgerBuilder IBurgerBuilder.AddTomato()
        {
            throw new NotImplementedException();
            _burger.Tomato = true;
            return this;
        }
    }
}
