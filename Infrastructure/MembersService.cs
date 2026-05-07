using System;
using Dapper;
using Domain;

namespace Infrastructure;

public class MembersService
{
    readonly DataContext context = new();
    public async Task<bool> AddMember(Members members)
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        if (string.IsNullOrWhiteSpace(members.FullName))
        {
            System.Console.WriteLine("Full name is requared");
            return false;
        }
        else if (string.IsNullOrWhiteSpace(members.Phone))
        {
            System.Console.WriteLine("Phone number is requared");
            return false;
        }

        var query = $@"insert into members(FullName, Phone, Email, MembershipDate)
                        values(@FullName, @Phone, @Email, @MembershipDate)";
        var a = await conn.ExecuteAsync(query, members);
        if (a <= 1)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<List<Members>> GetMembers()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = "select * from members";
        var a = await conn.QueryAsync<Members>(query);
        return a.ToList();
    }

    public async Task<Members?> GetMemberById(int id)
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var checking = "select * from members where memberid = id";
        var exists = await conn.ExecuteAsync(checking, new { id });
        if (exists == 0)
        {
            System.Console.WriteLine("Member is not found");
            return null;
        }

        var query = "select * from members where memberid = @id";
        return await conn.QueryFirstOrDefaultAsync<Members>(query, new { id });
    }

    public async Task<bool> UpdateMember(Members members)
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        if (string.IsNullOrWhiteSpace(members.FullName))
        {
            System.Console.WriteLine("Full nmae is requared");
            return false;
        }
        else if (string.IsNullOrWhiteSpace(members.Phone))
        {
            System.Console.WriteLine("Phone number is requared");
            return false;
        }

        var checking = "select * from members where memberid = @id";
        var exists = await conn.ExecuteAsync(checking, new { id = members.MemberId });
        if (exists == 0)
        {
            System.Console.WriteLine("Member is not found");
            return false;
        }

        var query = $@"update members set FullName = @FullName, Phone = @Phone, Email = @Email, MembershipDate = @MembershipDate
                        where memberid = @id";
        var a = await conn.ExecuteAsync(query, new { id = members.MemberId });

        if(a != 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<bool> DeletMember(int id)
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var checking = "select * from members where memberid = @id";
        var exists = await conn.ExecuteAsync(checking, new {id});
        if(exists == 0)
        {
            System.Console.WriteLine("Member is not found");
            return false;
        }

        var query = "delete from members where memberid = @id";
        var a = await conn.ExecuteAsync(query, new {id});
        if(a != 0)
        {
            return true;
        }
        else
        {
            return false;
        }
    }

    public async Task<Members?> GetMaxMember()
    {
        using var conn = context.GetNpgsqlConnection();
        conn.Open();

        var query = $@"select * from members where memberid = (
                        select count(*) from members
                        group by memberid
                        order by count(*) desc
                        limit 1)";
        return await conn.QuerySingleOrDefaultAsync<Members>(query);
    }
}
