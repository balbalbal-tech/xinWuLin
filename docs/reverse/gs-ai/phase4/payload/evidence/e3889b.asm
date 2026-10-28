
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000e3889b:
  e3889b:	55                   	push   rbp
  e3889c:	48 89 e5             	mov    rbp,rsp
  e3889f:	48 83 ec 40          	sub    rsp,0x40
  e388a3:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  e388a7:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e388ab:	48 89 c7             	mov    rdi,rax
  e388ae:	e8 44 c4 14 00       	call   f84cf7
  e388b3:	89 45 e0             	mov    DWORD PTR [rbp-0x20],eax
  e388b6:	c7 45 e4 00 00 00 00 	mov    DWORD PTR [rbp-0x1c],0x0
  e388bd:	c7 45 e8 01 00 00 00 	mov    DWORD PTR [rbp-0x18],0x1
  e388c4:	c7 45 ec 01 00 00 00 	mov    DWORD PTR [rbp-0x14],0x1
  e388cb:	8b 45 e0             	mov    eax,DWORD PTR [rbp-0x20]
  e388ce:	83 f8 02             	cmp    eax,0x2
  e388d1:	74 36                	je     e38909
  e388d3:	83 f8 03             	cmp    eax,0x3
  e388d6:	74 07                	je     e388df
  e388d8:	83 f8 01             	cmp    eax,0x1
  e388db:	74 56                	je     e38933
  e388dd:	eb 79                	jmp    e38958
  e388df:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e388e3:	be 03 00 00 00       	mov    esi,0x3
  e388e8:	48 89 c7             	mov    rdi,rax
  e388eb:	e8 aa cd 14 00       	call   f8569a
  e388f0:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e388f4:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  e388f7:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  e388fb:	78 0c                	js     e38909
  e388fd:	83 7d f0 0f          	cmp    DWORD PTR [rbp-0x10],0xf
  e38901:	7f 06                	jg     e38909
  e38903:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  e38906:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  e38909:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e3890d:	be 02 00 00 00       	mov    esi,0x2
  e38912:	48 89 c7             	mov    rdi,rax
  e38915:	e8 80 cd 14 00       	call   f8569a
  e3891a:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e3891e:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  e38921:	83 7d f4 00          	cmp    DWORD PTR [rbp-0xc],0x0
  e38925:	78 0c                	js     e38933
  e38927:	83 7d f4 17          	cmp    DWORD PTR [rbp-0xc],0x17
  e3892b:	7f 06                	jg     e38933
  e3892d:	8b 45 f4             	mov    eax,DWORD PTR [rbp-0xc]
  e38930:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  e38933:	48 8b 45 c8          	mov    rax,QWORD PTR [rbp-0x38]
  e38937:	be 01 00 00 00       	mov    esi,0x1
  e3893c:	48 89 c7             	mov    rdi,rax
  e3893f:	e8 56 cd 14 00       	call   f8569a
  e38944:	f2 0f 2c c0          	cvttsd2si eax,xmm0
  e38948:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  e3894b:	90                   	nop
  e3894c:	83 7d e4 00          	cmp    DWORD PTR [rbp-0x1c],0x0
  e38950:	0f 8e d1 00 00 00    	jle    e38a27
  e38956:	eb 0a                	jmp    e38962
  e38958:	b8 00 00 00 00       	mov    eax,0x0
  e3895d:	e9 ca 00 00 00       	jmp    e38a2c
  e38962:	48 8b 05 e7 28 05 01 	mov    rax,QWORD PTR [rip+0x10528e7]        # 1e8b250
  e38969:	8b 40 08             	mov    eax,DWORD PTR [rax+0x8]
  e3896c:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  e3896f:	0f 8e b2 00 00 00    	jle    e38a27
  e38975:	48 8b 05 4c 5b 05 01 	mov    rax,QWORD PTR [rip+0x1055b4c]        # 1e8e4c8
  e3897c:	48 8b 80 e8 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e8]
  e38983:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  e38986:	89 d6                	mov    esi,edx
  e38988:	48 89 c7             	mov    rdi,rax
  e3898b:	e8 9e 2a 68 ff       	call   4bb42e
  e38990:	48 89 45 f8          	mov    QWORD PTR [rbp-0x8],rax
  e38994:	48 83 7d f8 00       	cmp    QWORD PTR [rbp-0x8],0x0
  e38999:	0f 84 88 00 00 00    	je     e38a27
  e3899f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e389a3:	8b 80 5c 01 00 00    	mov    eax,DWORD PTR [rax+0x15c]
  e389a9:	83 f8 05             	cmp    eax,0x5
  e389ac:	74 79                	je     e38a27
  e389ae:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  e389b2:	8b 55 ec             	mov    edx,DWORD PTR [rbp-0x14]
  e389b5:	89 90 5c 01 00 00    	mov    DWORD PTR [rax+0x15c],edx
  e389bb:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  e389be:	89 c6                	mov    esi,eax
  e389c0:	48 8b 05 01 5b 05 01 	mov    rax,QWORD PTR [rip+0x1055b01]        # 1e8e4c8
  e389c7:	48 8d b8 e8 08 13 00 	lea    rdi,[rax+0x1308e8]
  e389ce:	e8 1b a5 6b ff       	call   4f2eee
  e389d3:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  e389d7:	48 8d 8a f8 0e 00 00 	lea    rcx,[rdx+0xef8]
  e389de:	ba 00 00 00 00       	mov    edx,0x0
  e389e3:	48 89 c6             	mov    rsi,rax
  e389e6:	48 89 cf             	mov    rdi,rcx
  e389e9:	e8 ce 27 75 ff       	call   58b1bc
  e389ee:	66 c7 45 d0 51 00    	mov    WORD PTR [rbp-0x30],0x51
  e389f4:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  e389f7:	66 89 45 d2          	mov    WORD PTR [rbp-0x2e],ax
  e389fb:	48 8b 55 f8          	mov    rdx,QWORD PTR [rbp-0x8]
  e389ff:	48 8d 45 d0          	lea    rax,[rbp-0x30]
  e38a03:	41 b8 01 00 00 00    	mov    r8d,0x1
  e38a09:	48 89 d1             	mov    rcx,rdx
  e38a0c:	ba 01 00 00 00       	mov    edx,0x1
  e38a11:	48 89 c6             	mov    rsi,rax
  e38a14:	48 8b 05 cd 3f 05 01 	mov    rax,QWORD PTR [rip+0x1053fcd]        # 1e8c9e8
  e38a1b:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  e38a22:	e8 3b 38 81 ff       	call   64c262
  e38a27:	b8 00 00 00 00       	mov    eax,0x0
  e38a2c:	c9                   	leave
  e38a2d:	c3                   	ret
