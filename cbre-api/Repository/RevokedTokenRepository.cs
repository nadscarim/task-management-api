using cbre_api.Data;
using Microsoft.EntityFrameworkCore;

namespace cbre_api.Repositories;

public class RevokedTokenRepository : IRevokedTokenRepository
{
    private readonly AppDbContext _context;
    public RevokedTokenRepository(AppDbContext context) => _context = context;

    public async Task AddAsync(string jti, DateTime expiresAt)
    {
        _context.RevokedTokens.Add(new RevokedToken { Jti = jti, ExpiresAt = expiresAt });
        await _context.SaveChangesAsync();
    }

    public async Task<bool> IsRevokedAsync(string jti) =>
        await _context.RevokedTokens.AnyAsync(t => t.Jti == jti);
}