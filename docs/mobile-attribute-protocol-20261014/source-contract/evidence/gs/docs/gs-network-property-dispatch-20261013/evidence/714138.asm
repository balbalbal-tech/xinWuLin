
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000714138 <_ZN17KSpecialAttribute13AddNeiLiPointEiP4KNpci@@Base>:
  714138:	55                   	push   rbp
  714139:	48 89 e5             	mov    rbp,rsp
  71413c:	53                   	push   rbx
  71413d:	48 83 ec 38          	sub    rsp,0x38
  714141:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  714145:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  714148:	48 89 55 c8          	mov    QWORD PTR [rbp-0x38],rdx
  71414c:	89 4d c4             	mov    DWORD PTR [rbp-0x3c],ecx
  71414f:	83 7d c4 00          	cmp    DWORD PTR [rbp-0x3c],0x0
  714153:	74 50                	je     7141a5 <_ZN17KSpecialAttribute13AddNeiLiPointEiP4KNpci@@Base+0x6d>
  714155:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  714159:	48 05 c0 01 00 00    	add    rax,0x1c0
  71415f:	be 0f 00 00 00       	mov    esi,0xf
  714164:	48 89 c7             	mov    rdi,rax
  714167:	e8 ce 06 dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  71416c:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  71416f:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  714172:	3b 45 e8             	cmp    eax,DWORD PTR [rbp-0x18]
  714175:	7e 09                	jle    714180 <_ZN17KSpecialAttribute13AddNeiLiPointEiP4KNpci@@Base+0x48>
  714177:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  71417a:	83 e8 01             	sub    eax,0x1
  71417d:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  714180:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  714183:	89 c2                	mov    edx,eax
  714185:	f7 da                	neg    edx
  714187:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  71418b:	48 05 c0 01 00 00    	add    rax,0x1c0
  714191:	b9 01 00 00 00       	mov    ecx,0x1
  714196:	be 0f 00 00 00       	mov    esi,0xf
  71419b:	48 89 c7             	mov    rdi,rax
  71419e:	e8 3d 6a ef ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  7141a3:	eb 69                	jmp    71420e <_ZN17KSpecialAttribute13AddNeiLiPointEiP4KNpci@@Base+0xd6>
  7141a5:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7141a9:	48 05 c0 01 00 00    	add    rax,0x1c0
  7141af:	be 0e 00 00 00       	mov    esi,0xe
  7141b4:	48 89 c7             	mov    rdi,rax
  7141b7:	e8 7e 06 dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  7141bc:	89 c3                	mov    ebx,eax
  7141be:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7141c2:	48 05 c0 01 00 00    	add    rax,0x1c0
  7141c8:	be 0f 00 00 00       	mov    esi,0xf
  7141cd:	48 89 c7             	mov    rdi,rax
  7141d0:	e8 65 06 dc ff       	call   4d483a <_ZN19tagGLOBAL_FUNCTIONSD1Ev@@Base+0x157c0>
  7141d5:	89 da                	mov    edx,ebx
  7141d7:	29 c2                	sub    edx,eax
  7141d9:	89 d0                	mov    eax,edx
  7141db:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  7141de:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  7141e1:	3b 45 ec             	cmp    eax,DWORD PTR [rbp-0x14]
  7141e4:	7e 06                	jle    7141ec <_ZN17KSpecialAttribute13AddNeiLiPointEiP4KNpci@@Base+0xb4>
  7141e6:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  7141e9:	89 45 d4             	mov    DWORD PTR [rbp-0x2c],eax
  7141ec:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  7141f0:	48 8d 98 c0 01 00 00 	lea    rbx,[rax+0x1c0]
  7141f7:	8b 45 d4             	mov    eax,DWORD PTR [rbp-0x2c]
  7141fa:	b9 01 00 00 00       	mov    ecx,0x1
  7141ff:	89 c2                	mov    edx,eax
  714201:	be 0f 00 00 00       	mov    esi,0xf
  714206:	48 89 df             	mov    rdi,rbx
  714209:	e8 d2 69 ef ff       	call   60abe0 <_ZN8BinSTreeI17KItemDropRateNodeED1Ev@@Base+0xb64c>
  71420e:	48 83 c4 38          	add    rsp,0x38
  714212:	5b                   	pop    rbx
  714213:	c9                   	leave
  714214:	c3                   	ret
