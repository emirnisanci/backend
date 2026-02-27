#!/bin/bash
# SQL Server Connection Test Script
# Jenkins server'dan SQL Server'a erişimi test eder

echo "=========================================="
echo "SQL Server Connection Test"
echo "=========================================="
echo ""

SQL_SERVER="10.10.41.2"
SQL_PORT="1433"

echo "Testing connection to SQL Server:"
echo "  Host: ${SQL_SERVER}"
echo "  Port: ${SQL_PORT}"
echo ""

# 1. Ping testi
echo "1. Ping Test:"
if ping -c 3 ${SQL_SERVER} > /dev/null 2>&1; then
    echo "   ✅ Ping successful"
else
    echo "   ❌ Ping failed"
fi
echo ""

# 2. Port kontrolü (telnet)
echo "2. Port Connection Test (telnet):"
if timeout 3 bash -c "echo > /dev/tcp/${SQL_SERVER}/${SQL_PORT}" 2>/dev/null; then
    echo "   ✅ Port ${SQL_PORT} is open and accessible"
else
    echo "   ❌ Cannot connect to port ${SQL_PORT}"
    echo "   Possible issues:"
    echo "     - SQL Server is down"
    echo "     - Firewall blocking connection"
    echo "     - Wrong IP address"
fi
echo ""

# 3. Netcat testi (nc varsa)
echo "3. Netcat Test (if available):"
if command -v nc &> /dev/null; then
    if nc -zv ${SQL_SERVER} ${SQL_PORT} 2>&1 | grep -q "succeeded"; then
        echo "   ✅ Netcat connection successful"
    else
        echo "   ❌ Netcat connection failed"
    fi
else
    echo "   ⚠️  Netcat not installed (skipped)"
fi
echo ""

# 4. Routing check
echo "4. Network Route:"
echo "   Checking route to ${SQL_SERVER}:"
ip route get ${SQL_SERVER} 2>/dev/null || route get ${SQL_SERVER} 2>/dev/null || echo "   ⚠️  Cannot determine route"
echo ""

echo "=========================================="
echo "Test Summary"
echo "=========================================="
echo ""
echo "If all tests passed (✅):"
echo "  → SQL Server is accessible from Jenkins"
echo "  → deployment script should work"
echo ""
echo "If tests failed (❌):"
echo "  → Check firewall rules"
echo "  → Verify SQL Server is running"
echo "  → Check network connectivity"
echo ""
echo "Next steps:"
echo "  1. If connection OK: Run Jenkins deployment"
echo "  2. If connection fails: Use deploy-option-c (skip migration)"
echo ""
