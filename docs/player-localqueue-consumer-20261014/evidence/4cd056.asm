
/tmp/jianxia-gs-movement-static-recovery-20261014/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000004cd056 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xdfdc>:
  4cd056:	55                   	push   rbp
  4cd057:	48 89 e5             	mov    rbp,rsp
  4cd05a:	48 83 ec 20          	sub    rsp,0x20
  4cd05e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  4cd062:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  4cd065:	48 8b 05 5c 14 9c 01 	mov    rax,QWORD PTR [rip+0x19c145c]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cd06c:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  4cd073:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  4cd076:	89 d6                	mov    esi,edx
  4cd078:	48 89 c7             	mov    rdi,rax
  4cd07b:	e8 bc 7e 00 00       	call   4d4f3c <_ZN9KBlueBossD1Ev@@Base+0x456>
  4cd080:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  4cd084:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  4cd089:	74 1d                	je     4cd0a8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe02e>
  4cd08b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cd08f:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4cd095:	48 89 c7             	mov    rdi,rax
  4cd098:	e8 3f 77 00 00       	call   4d47dc <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15762>
  4cd09d:	85 c0                	test   eax,eax
  4cd09f:	75 07                	jne    4cd0a8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe02e>
  4cd0a1:	b8 01 00 00 00       	mov    eax,0x1
  4cd0a6:	eb 05                	jmp    4cd0ad <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe033>
  4cd0a8:	b8 00 00 00 00       	mov    eax,0x0
  4cd0ad:	84 c0                	test   al,al
  4cd0af:	74 27                	je     4cd0d8 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe05e>
  4cd0b1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  4cd0b5:	48 05 a0 5f 00 00    	add    rax,0x5fa0
  4cd0bb:	48 89 c6             	mov    rsi,rax
  4cd0be:	48 8b 05 03 14 9c 01 	mov    rax,QWORD PTR [rip+0x19c1403]        # 1e8e4c8 <g_GlobalVariable@@Base-0xd99d8>
  4cd0c5:	48 8d b8 c0 0a 13 00 	lea    rdi,[rax+0x130ac0]
  4cd0cc:	e8 3f 77 00 00       	call   4d4810 <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x15796>
  4cd0d1:	b8 01 00 00 00       	mov    eax,0x1
  4cd0d6:	eb 05                	jmp    4cd0dd <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0xe063>
  4cd0d8:	b8 00 00 00 00       	mov    eax,0x0
  4cd0dd:	c9                   	leave
  4cd0de:	c3                   	ret
