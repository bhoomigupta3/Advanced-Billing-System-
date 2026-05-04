using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;


namespace app_logic
{



    public abstract class base_calc
    {
        public abstract decimal get_total(decimal units);
    }
    public class fixed_val : base_calc
    {

        private readonly decimal _amt;
        public fixed_val(decimal val)
        {


            _amt = val;
        }


        public override decimal get_total(decimal units)
        {
            return _amt;
        }
    }


    public class per_unit : base_calc
    {
        private readonly decimal _rate;



        public per_unit(decimal price)
        {
            _rate = price;
        }
        public override decimal get_total(decimal units)
        {

            return units * _rate;
        }

    }
    public class slab_work : base_calc
    {
        public override decimal get_total(decimal units)
        {
            if (units <= 100)
            {
                return units * 15m;
            }


            return (100 * 15m) + ((units - 100) * 10m);
        }
    }



    public enum bill_step
    {
        setup,
        done,
        paid
    }


    public class paper_copy
    {
        private decimal _cash;
        public Guid id_num { get; private set; }


        public bill_step state { get; private set; }
        public decimal cash_val
        {
            get => _cash;


            set
            {
                if (state != bill_step.setup)
                {
                    throw new InvalidOperationException();
                }
                _cash = value;
            }
        }



        public paper_copy()
        {
            id_num = Guid.NewGuid();
            state = bill_step.setup;
        }
        public void shift_done()
        {


            if (state != bill_step.setup)
            {
                throw new InvalidOperationException();
            }
            state = bill_step.done;
        }


        public void shift_paid()
        {
            if (state != bill_step.done)
            {
                throw new InvalidOperationException();
            }



            state = bill_step.paid;
        }
    }
    public interface discount_rule
    {


        decimal apply_cut(decimal old_val, decimal usage);
    }
    public class season_cut : discount_rule
    {
        private readonly decimal _drop;


        public season_cut(decimal pct)
        {
            _drop = pct;
        }


        public decimal apply_cut(decimal old_val, decimal usage)
        {
            return old_val - (old_val * _drop);
        }
    }



    public class bulk_cut : discount_rule
    {
        private readonly decimal _limit;
        private readonly decimal _minus;
        public bulk_cut(decimal lim, decimal sub)
        {
            _limit = lim;
            _minus = sub;


        }
        public decimal apply_cut(decimal old_val, decimal usage)
        {
            if (usage >= _limit)
            {


                return old_val - _minus;
            }
            return old_val;
        }
    }
    public class code_cut : discount_rule
    {


        private readonly decimal _flat;
        public code_cut(decimal val)
        {
            _flat = val;
        }
        public decimal apply_cut(decimal old_val, decimal usage)
        {


            return Math.Max(0, old_val - _flat);
        }
    }
    public class user_info
    {
        public Guid u_id { get; set; }


        public string? u_name { get; set; }
    }
    public class plan_link
    {



        public Guid l_id { get; set; }
        public Guid u_id { get; set; }
    }
    public class tier_info
    {
        public Guid t_id { get; set; }


        public string? t_name { get; set; }
    }
    public class pay_log
    {
        public Guid p_id { get; set; }
        public Guid id_num { get; set; }


        public decimal p_amt { get; set; }
    }


    public class data_box : DbContext
    {
        public DbSet<user_info> all_users { get; set; }
        public DbSet<plan_link> all_links { get; set; }


        public DbSet<tier_info> all_tiers { get; set; }
        public DbSet<paper_copy> all_papers { get; set; }
        public DbSet<pay_log> all_logs { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder opt)
        {



            opt.UseSqlServer("Server=localhost;Database=test_db;Trusted_Connection=True;");
        }
    }
    public class run_it
    {


        public static void Main(string[] args)
        {
            var bill = new paper_copy();
            bill.cash_val = 1200.00m;


            Console.WriteLine("state: " + bill.state);
            bill.shift_done();


            Console.WriteLine("state: " + bill.state);
            var calc = new slab_work();



            decimal res = calc.get_total(150);
            Console.WriteLine("total: " + res);
        }
    }
}