
exact-hash-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006aaeda <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x10f8>:
  6aaeda:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aaede:	48 89 c7             	mov    rdi,rax
  6aaee1:	e8 e2 66 00 00       	call   6b15c8 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x77e6>
  6aaee6:	89 45 d8             	mov    DWORD PTR [rbp-0x28],eax
  6aaee9:	83 7d d8 00          	cmp    DWORD PTR [rbp-0x28],0x0
  6aaeed:	7e 19                	jle    6aaf08 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x1126>
  6aaeef:	8b 45 d8             	mov    eax,DWORD PTR [rbp-0x28]
  6aaef2:	89 c6                	mov    esi,eax
  6aaef4:	48 8b 05 25 2a 7e 01 	mov    rax,QWORD PTR [rip+0x17e2a25]        # 1e8d920 <g_SkillManager@@Base-0x8bfac0>
  6aaefb:	48 89 c7             	mov    rdi,rax
  6aaefe:	e8 4d c3 f2 ff       	call   5d7250 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5982>
  6aaf03:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6aaf06:	eb 0d                	jmp    6aaf15 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x1133>
  6aaf08:	48 8b 85 78 ff ff ff 	mov    rax,QWORD PTR [rbp-0x88]
  6aaf0f:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6aaf12:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  6aaf15:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aaf19:	48 05 c0 01 00 00    	add    rax,0x1c0
  6aaf1f:	be 98 00 00 00       	mov    esi,0x98
  6aaf24:	48 89 c7             	mov    rdi,rax
  6aaf27:	e8 0e 99 e2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6aaf2c:	89 45 dc             	mov    DWORD PTR [rbp-0x24],eax
  6aaf2f:	83 7d dc 00          	cmp    DWORD PTR [rbp-0x24],0x0
  6aaf33:	79 05                	jns    6aaf3a <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x1158>
  6aaf35:	f7 5d dc             	neg    DWORD PTR [rbp-0x24]
  6aaf38:	eb 07                	jmp    6aaf41 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x115f>
  6aaf3a:	c7 45 dc 00 00 00 00 	mov    DWORD PTR [rbp-0x24],0x0
  6aaf41:	c7 45 e0 00 00 00 00 	mov    DWORD PTR [rbp-0x20],0x0
  6aaf48:	83 bd 6c ff ff ff 00 	cmp    DWORD PTR [rbp-0x94],0x0
  6aaf4f:	75 28                	jne    6aaf79 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x1197>
  6aaf51:	83 7d d4 08          	cmp    DWORD PTR [rbp-0x2c],0x8
  6aaf55:	75 2e                	jne    6aaf85 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x11a3>
  6aaf57:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6aaf5a:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  6aaf5d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aaf61:	48 05 c0 01 00 00    	add    rax,0x1c0
  6aaf67:	be 93 00 00 00       	mov    esi,0x93
  6aaf6c:	48 89 c7             	mov    rdi,rax
  6aaf6f:	e8 c6 98 e2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6aaf74:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  6aaf77:	eb 0c                	jmp    6aaf85 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x11a3>
  6aaf79:	83 7d d4 08          	cmp    DWORD PTR [rbp-0x2c],0x8
  6aaf7d:	75 06                	jne    6aaf85 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x11a3>
  6aaf7f:	8b 45 dc             	mov    eax,DWORD PTR [rbp-0x24]
  6aaf82:	01 45 e0             	add    DWORD PTR [rbp-0x20],eax
  6aaf85:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  6aaf8b:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  6aaf92:	48 63 d0             	movsxd rdx,eax
  6aaf95:	48 89 d0             	mov    rax,rdx
  6aaf98:	48 c1 e0 02          	shl    rax,0x2
  6aaf9c:	48 01 d0             	add    rax,rdx
  6aaf9f:	48 01 c0             	add    rax,rax
  6aafa2:	48 01 d0             	add    rax,rdx
  6aafa5:	48 c1 e0 05          	shl    rax,0x5
  6aafa9:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6aafad:	48 05 c8 00 00 00    	add    rax,0xc8
  6aafb3:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6aafb6:	8b 55 e0             	mov    edx,DWORD PTR [rbp-0x20]
  6aafb9:	89 d1                	mov    ecx,edx
  6aafbb:	29 c1                	sub    ecx,eax
  6aafbd:	89 c8                	mov    eax,ecx
