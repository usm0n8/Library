using System;
using Domain;
using Infrastructure;
using Microsoft.AspNetCore.Mvc;

namespace WebApi.MapController;

public class MembersController
{
    MembersService membersService = new();
    [HttpPost]
    public async Task<bool> AddMember(Members members)
    {
        return await membersService.AddMember(members);
    }

    [HttpGet]
    public async Task<List<Members>> GetMembers()
    {
        return await membersService.GetMembers();
    }

    [HttpGet("{id::int}")]
    public async Task<Members?> GetMemberById(int id)
    {
        return await membersService.GetMemberById(id);
    }

    [HttpPut("{id::int}")]
    public async Task UpdateMember(int id, Members members)
    {
        members.MemberId = id;
        await membersService.UpdateMember(members);
    }

    [HttpDelete("{id::int}")]
    public async Task DeleteMember(int id)
    {
        await membersService.DeletMember(id);
    }

    
}
