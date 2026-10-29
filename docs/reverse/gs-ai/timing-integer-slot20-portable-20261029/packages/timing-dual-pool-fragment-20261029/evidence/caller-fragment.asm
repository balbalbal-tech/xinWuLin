
verified-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006aac7a <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xe98>:
  6aac7a:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aac7e:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  6aac84:	83 f8 07             	cmp    eax,0x7
  6aac87:	0f 85 60 01 00 00    	jne    6aaded <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x100b>
  6aac8d:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aac91:	8b 80 e8 00 00 00    	mov    eax,DWORD PTR [rax+0xe8]
  6aac97:	85 c0                	test   eax,eax
  6aac99:	0f 8e 4e 01 00 00    	jle    6aaded <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x100b>
  6aac9f:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aaca3:	8b 80 48 13 00 00    	mov    eax,DWORD PTR [rax+0x1348]
  6aaca9:	85 c0                	test   eax,eax
  6aacab:	0f 8e 3c 01 00 00    	jle    6aaded <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x100b>
  6aacb1:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aacb5:	8b 90 e8 00 00 00    	mov    edx,DWORD PTR [rax+0xe8]
  6aacbb:	48 8b 05 06 38 7e 01 	mov    rax,QWORD PTR [rip+0x17e3806]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6aacc2:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  6aacc9:	89 d6                	mov    esi,edx
  6aaccb:	48 89 c7             	mov    rdi,rax
  6aacce:	e8 5b 07 e1 ff       	call   4bb42e <_ZN16KSmartReleasePtrI8ITabFileED1Ev@@Base+0x91a>
  6aacd3:	48 89 45 c0          	mov    QWORD PTR [rbp-0x40],rax
  6aacd7:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aacdb:	8b 90 48 13 00 00    	mov    edx,DWORD PTR [rax+0x1348]
  6aace1:	48 8b 05 e0 37 7e 01 	mov    rax,QWORD PTR [rip+0x17e37e0]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  6aace8:	48 8b 80 f8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9f8]
  6aacef:	89 d6                	mov    esi,edx
  6aacf1:	48 89 c7             	mov    rdi,rax
  6aacf4:	e8 87 91 e4 ff       	call   4f3e80 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0xada>
  6aacf9:	48 89 45 c8          	mov    QWORD PTR [rbp-0x38],rax
  6aacfd:	48 83 7d c0 00       	cmp    QWORD PTR [rbp-0x40],0x0
  6aad02:	74 52                	je     6aad56 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xf74>
  6aad04:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6aad08:	48 89 c7             	mov    rdi,rax
  6aad0b:	e8 ba f1 e0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  6aad10:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  6aad14:	8b 92 ec 00 00 00    	mov    edx,DWORD PTR [rdx+0xec]
  6aad1a:	39 d0                	cmp    eax,edx
  6aad1c:	75 38                	jne    6aad56 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xf74>
  6aad1e:	48 83 7d c8 00       	cmp    QWORD PTR [rbp-0x38],0x0
  6aad23:	74 31                	je     6aad56 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xf74>
  6aad25:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6aad29:	48 89 c7             	mov    rdi,rax
  6aad2c:	e8 99 f1 e0 ff       	call   4b9eca <Decrypt@@Base+0xc6fb>
  6aad31:	48 8b 55 90          	mov    rdx,QWORD PTR [rbp-0x70]
  6aad35:	8b 92 44 13 00 00    	mov    edx,DWORD PTR [rdx+0x1344]
  6aad3b:	39 d0                	cmp    eax,edx
  6aad3d:	75 17                	jne    6aad56 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xf74>
  6aad3f:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6aad43:	48 89 c7             	mov    rdi,rax
  6aad46:	e8 a7 25 0a 00       	call   74d2f2 <_ZN17KSpecialAttribute27FUNC_COST_LINGLI_PER_SECONDEiP4KNpci@@Base+0x1d71e>
  6aad4b:	84 c0                	test   al,al
  6aad4d:	74 07                	je     6aad56 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xf74>
  6aad4f:	b8 01 00 00 00       	mov    eax,0x1
  6aad54:	eb 05                	jmp    6aad5b <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xf79>
  6aad56:	b8 00 00 00 00       	mov    eax,0x0
  6aad5b:	84 c0                	test   al,al
  6aad5d:	0f 84 cb 00 00 00    	je     6aae2e <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x104c>
  6aad63:	83 bd 6c ff ff ff 00 	cmp    DWORD PTR [rbp-0x94],0x0
  6aad6a:	75 42                	jne    6aadae <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xfcc>
  6aad6c:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6aad70:	48 05 c0 01 00 00    	add    rax,0x1c0
  6aad76:	be 92 00 00 00       	mov    esi,0x92
  6aad7b:	48 89 c7             	mov    rdi,rax
  6aad7e:	e8 b7 9a e2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6aad83:	89 c3                	mov    ebx,eax
  6aad85:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6aad89:	8b 48 78             	mov    ecx,DWORD PTR [rax+0x78]
  6aad8c:	ba 67 66 66 66       	mov    edx,0x66666667
  6aad91:	89 c8                	mov    eax,ecx
  6aad93:	f7 ea                	imul   edx
  6aad95:	c1 fa 02             	sar    edx,0x2
  6aad98:	89 c8                	mov    eax,ecx
  6aad9a:	c1 f8 1f             	sar    eax,0x1f
  6aad9d:	89 d1                	mov    ecx,edx
  6aad9f:	29 c1                	sub    ecx,eax
  6aada1:	89 c8                	mov    eax,ecx
  6aada3:	8d 04 03             	lea    eax,[rbx+rax*1]
  6aada6:	01 45 b4             	add    DWORD PTR [rbp-0x4c],eax
  6aada9:	e9 81 00 00 00       	jmp    6aae2f <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x104d>
  6aadae:	48 8b 45 c0          	mov    rax,QWORD PTR [rbp-0x40]
  6aadb2:	48 05 c0 01 00 00    	add    rax,0x1c0
  6aadb8:	be a2 00 00 00       	mov    esi,0xa2
  6aadbd:	48 89 c7             	mov    rdi,rax
  6aadc0:	e8 75 9a e2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6aadc5:	89 c3                	mov    ebx,eax
  6aadc7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  6aadcb:	8b 48 78             	mov    ecx,DWORD PTR [rax+0x78]
  6aadce:	ba 67 66 66 66       	mov    edx,0x66666667
  6aadd3:	89 c8                	mov    eax,ecx
  6aadd5:	f7 ea                	imul   edx
  6aadd7:	c1 fa 02             	sar    edx,0x2
  6aadda:	89 c8                	mov    eax,ecx
  6aaddc:	c1 f8 1f             	sar    eax,0x1f
  6aaddf:	89 d1                	mov    ecx,edx
  6aade1:	29 c1                	sub    ecx,eax
  6aade3:	89 c8                	mov    eax,ecx
  6aade5:	8d 04 03             	lea    eax,[rbx+rax*1]
  6aade8:	01 45 b8             	add    DWORD PTR [rbp-0x48],eax
  6aadeb:	eb 42                	jmp    6aae2f <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x104d>
  6aaded:	83 bd 6c ff ff ff 00 	cmp    DWORD PTR [rbp-0x94],0x0
  6aadf4:	75 1c                	jne    6aae12 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x1030>
  6aadf6:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aadfa:	48 05 c0 01 00 00    	add    rax,0x1c0
  6aae00:	be 92 00 00 00       	mov    esi,0x92
  6aae05:	48 89 c7             	mov    rdi,rax
  6aae08:	e8 2d 9a e2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6aae0d:	01 45 b4             	add    DWORD PTR [rbp-0x4c],eax
  6aae10:	eb 1d                	jmp    6aae2f <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x104d>
  6aae12:	48 8b 45 90          	mov    rax,QWORD PTR [rbp-0x70]
  6aae16:	48 05 c0 01 00 00    	add    rax,0x1c0
  6aae1c:	be a2 00 00 00       	mov    esi,0xa2
  6aae21:	48 89 c7             	mov    rdi,rax
  6aae24:	e8 11 9a e2 ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  6aae29:	01 45 b8             	add    DWORD PTR [rbp-0x48],eax
  6aae2c:	eb 01                	jmp    6aae2f <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x104d>
  6aae2e:	90                   	nop
