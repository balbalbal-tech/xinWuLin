
exact-hash-original-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006aab01 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xd1f>:
  6aab01:	83 bd 6c ff ff ff 00 	cmp    DWORD PTR [rbp-0x94],0x0
  6aab08:	75 35                	jne    6aab3f <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xd5d>
  6aab0a:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  6aab10:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  6aab17:	48 63 d0             	movsxd rdx,eax
  6aab1a:	48 89 d0             	mov    rax,rdx
  6aab1d:	48 c1 e0 02          	shl    rax,0x2
  6aab21:	48 01 d0             	add    rax,rdx
  6aab24:	48 01 c0             	add    rax,rax
  6aab27:	48 01 d0             	add    rax,rdx
  6aab2a:	48 c1 e0 05          	shl    rax,0x5
  6aab2e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6aab32:	48 05 c8 00 00 00    	add    rax,0xc8
  6aab38:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6aab3b:	85 c0                	test   eax,eax
  6aab3d:	79 46                	jns    6aab85 <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0xda3>
  6aab3f:	83 bd 6c ff ff ff 01 	cmp    DWORD PTR [rbp-0x94],0x1
  6aab46:	0f 85 8e 03 00 00    	jne    6aaeda <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x10f8>
  6aab4c:	8b 85 70 ff ff ff    	mov    eax,DWORD PTR [rbp-0x90]
  6aab52:	48 8b 8d 78 ff ff ff 	mov    rcx,QWORD PTR [rbp-0x88]
  6aab59:	48 63 d0             	movsxd rdx,eax
  6aab5c:	48 89 d0             	mov    rax,rdx
  6aab5f:	48 c1 e0 02          	shl    rax,0x2
  6aab63:	48 01 d0             	add    rax,rdx
  6aab66:	48 01 c0             	add    rax,rax
  6aab69:	48 01 d0             	add    rax,rdx
  6aab6c:	48 c1 e0 05          	shl    rax,0x5
  6aab70:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  6aab74:	48 05 cc 00 00 00    	add    rax,0xcc
  6aab7a:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  6aab7d:	85 c0                	test   eax,eax
  6aab7f:	0f 88 55 03 00 00    	js     6aaeda <_ZN6KSkill20SprintEffectCallbackEiibiii@@Base+0x10f8>
