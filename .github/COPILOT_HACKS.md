# Ultimate Copilot Efficiency Hacks

## SETUP VALIDATION
Test these in order to see what actually works:

1. Check if copilot-instructions.md is loaded: Ask Copilot "What instructions are you following?" 
2. Test prompt file: Type `#prompt:verification-mode` in chat
3. Reference this file: Type `#file:.github/copilot-instructions.md` in chat

## MAXIMUM EFFICIENCY HACKS

### 1. Context Stacking (GAME CHANGER)
```
#file:path/to/file1.js #file:path/to/file2.css #solution Tell me about the integration between these files
```
- Loads multiple files at once
- References entire solution
- No need to explain context repeatedly

### 2. Persistent Instructions via File References
Instead of repeating instructions, use:
```
#file:.github/copilot-instructions.md Follow these rules and [your actual request]
```

### 3. Smart Prompt Chaining
Start conversations with:
```
#prompt:verification-mode #solution Before doing anything, understand my project structure, then [your request]
```

### 4. Agent Mode Mastery
- Enable Agent mode in chat
- Let Copilot run tools and make changes
- Use "Continue" buttons instead of doing tasks yourself
- This maintains context across multiple operations

### 5. Multi-Model Strategy
- Use Claude 3.5 Sonnet for complex reasoning
- Use GPT-4 for code generation
- Switch models based on task type

### 6. Zero-Repetition Workflow
Create a startup prompt:
```
#file:.github/copilot-instructions.md #solution #workspace I'm working on [project type]. Apply my behavioral rules. Understand the codebase. Ask specific questions if you need clarification.
```

### 7. Error Prevention Protocol
Always ask Copilot:
"What could go wrong with this approach? Test it first."

### 8. Context Preservation
Use inline chat (Ctrl+I) to keep conversation context while editing files

### 9. Batch Operations
Instead of single requests, use:
"Analyze all files in /src, identify issues, create fixes, test them"

### 10. Template Creation
Save complex prompts as .prompt.md files for reuse

## VERIFICATION COMMANDS

Test these to confirm setup:
1. `#file:.github/copilot-instructions.md Are you following these instructions?`
2. `#prompt:verification-mode Test this mode activation`
3. `#solution Tell me about my project structure`

## TROUBLESHOOTING

If instructions aren't followed:
1. Check VS Code settings for custom instructions
2. Restart VS Code
3. Use explicit file references in every chat
4. Switch to Agent mode
