#!/usr/bin/env python3
"""
Script to fix DbContext usage in AiWorkerService.cs
Replaces _context with context and adds DbContextFactory creation at method start.
"""

import re

def fix_method(method_content):
    """Add context creation at method start and replace _context with context"""
    # Skip if already has context creation
    if 'await using var context' in method_content or 'using var context' in method_content:
        return method_content

    # Find first line after method opening brace
    lines = method_content.split('\n')
    result = []
    added_context = False
    brace_count = 0
    in_method_body = False

    for i, line in enumerate(lines):
        result.append(line)

        # Track braces to find method body start
        brace_count += line.count('{') - line.count('}')

        # Add context creation after first opening brace (method body start)
        if not added_context and '{' in line and not in_method_body:
            in_method_body = True
            # Check next line for try block
            if i + 1 < len(lines) and 'try' in lines[i + 1]:
                # Add after try block opens
                result.append('            await using var context = await _contextFactory.CreateDbContextAsync();')
                added_context = True
            else:
                # Add immediately after opening brace
                result.append('        await using var context = await _contextFactory.CreateDbContextAsync();')
                added_context = True

    # Replace _context with context
    content = '\n'.join(result)
    content = re.sub(r'\b_context\.', 'context.', content)
    content = re.sub(r'\b_context\b', 'context', content)

    return content

# Read file
with open('src/AICompanion.App/Services/AiWorkerService.cs', 'r', encoding='utf-8') as f:
    content = f.read()

# Find all public/private async methods
method_pattern = r'((?:public|private)\s+async\s+Task<[^>]+>\s+\w+Async\([^)]*\)[^{]*\{(?:[^{}]|{[^{}]*})*\})'

matches = list(re.finditer(method_pattern, content, re.MULTILINE | re.DOTALL))
print(f"Found {len(matches)} async methods")

# Process each method
for match in reversed(matches):  # Reverse to maintain positions
    original = match.group(0)
    fixed = fix_method(original)
    if original != fixed:
        content = content[:match.start()] + fixed + content[match.end():]
        print(f"Fixed method at position {match.start()}")

# Write back
with open('src/AICompanion.App/Services/AiWorkerService.cs', 'w', encoding='utf-8') as f:
    f.write(content)

print("✅ Done! Fixed all async methods in AiWorkerService.cs")
