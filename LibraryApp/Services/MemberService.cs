using LibraryApp.Abstract;
using LibraryApp.DTOs;
using LibraryApp.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryApp.Services
{
    public class MemberService : IMemberService
    {
        private readonly LibraryContext _context;

        public MemberService(LibraryContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<MemberDto>> GetAllMembersAsync()
        {
            var members = await _context.Members
                .Select(m => new MemberDto
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                })
                .ToListAsync();

            return members;
        }

        public async Task<MemberDto?> GetMemberByIdAsync(int id)
        {
            var member = await _context.Members
                .Where(m => m.Id == id)
                .Select(m => new MemberDto
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                })
                .FirstOrDefaultAsync();

            return member;
        }

        public async Task<MemberDto> CreateMemberAsync(CreateMemberDto createMemberDto)
        {
            var member = new Member
            {
                FirstName = createMemberDto.FirstName,
                LastName = createMemberDto.LastName,
                Email = createMemberDto.Email,
                PhoneNumber = createMemberDto.PhoneNumber,
                Address = createMemberDto.Address,
                MembershipDate = DateTime.UtcNow,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _context.Members.Add(member);
            await _context.SaveChangesAsync();

            var memberDto = new MemberDto
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                MembershipDate = member.MembershipDate,
                IsActive = member.IsActive,
                CreatedAt = member.CreatedAt,
                UpdatedAt = member.UpdatedAt
            };

            return memberDto;
        }

        public async Task<MemberDto?> UpdateMemberAsync(int id, UpdateMemberDto updateMemberDto)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return null;
            }

            if (updateMemberDto.FirstName != null) member.FirstName = updateMemberDto.FirstName;
            if (updateMemberDto.LastName != null) member.LastName = updateMemberDto.LastName;
            if (updateMemberDto.Email != null) member.Email = updateMemberDto.Email;
            if (updateMemberDto.PhoneNumber != null) member.PhoneNumber = updateMemberDto.PhoneNumber;
            if (updateMemberDto.Address != null) member.Address = updateMemberDto.Address;
            if (updateMemberDto.IsActive.HasValue) member.IsActive = updateMemberDto.IsActive.Value;

            member.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var memberDto = new MemberDto
            {
                Id = member.Id,
                FirstName = member.FirstName,
                LastName = member.LastName,
                Email = member.Email,
                PhoneNumber = member.PhoneNumber,
                Address = member.Address,
                MembershipDate = member.MembershipDate,
                IsActive = member.IsActive,
                CreatedAt = member.CreatedAt,
                UpdatedAt = member.UpdatedAt
            };

            return memberDto;
        }

        public async Task<bool> DeleteMemberAsync(int id)
        {
            var member = await _context.Members.FindAsync(id);
            if (member == null)
            {
                return false;
            }

            _context.Members.Remove(member);
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<IEnumerable<MemberDto>> SearchMembersAsync(string searchTerm)
        {
            var members = await _context.Members
                .Where(m => m.FirstName.Contains(searchTerm) ||
                           m.LastName.Contains(searchTerm) ||
                           m.Email.Contains(searchTerm))
                .Select(m => new MemberDto
                {
                    Id = m.Id,
                    FirstName = m.FirstName,
                    LastName = m.LastName,
                    Email = m.Email,
                    PhoneNumber = m.PhoneNumber,
                    Address = m.Address,
                    MembershipDate = m.MembershipDate,
                    IsActive = m.IsActive,
                    CreatedAt = m.CreatedAt,
                    UpdatedAt = m.UpdatedAt
                })
                .ToListAsync();

            return members;
        }
    }
}