
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

0000000000f5afd8 <.data+0xb5afd8>:
  f5afd8:	55                   	push   rbp
  f5afd9:	48 89 e5             	mov    rbp,rsp
  f5afdc:	53                   	push   rbx
  f5afdd:	48 83 ec 58          	sub    rsp,0x58
  f5afe1:	48 89 7d b8          	mov    QWORD PTR [rbp-0x48],rdi
  f5afe5:	89 75 b4             	mov    DWORD PTR [rbp-0x4c],esi
  f5afe8:	89 55 b0             	mov    DWORD PTR [rbp-0x50],edx
  f5afeb:	89 4d ac             	mov    DWORD PTR [rbp-0x54],ecx
  f5afee:	4c 89 45 a0          	mov    QWORD PTR [rbp-0x60],r8
  f5aff2:	c7 45 ec 00 00 00 00 	mov    DWORD PTR [rbp-0x14],0x0
  f5aff9:	8b 45 b0             	mov    eax,DWORD PTR [rbp-0x50]
  f5affc:	8d 70 ff             	lea    esi,[rax-0x1]
  f5afff:	8b 45 b4             	mov    eax,DWORD PTR [rbp-0x4c]
  f5b002:	8d 58 ff             	lea    ebx,[rax-0x1]
  f5b005:	48 8d 55 c0          	lea    rdx,[rbp-0x40]
  f5b009:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  f5b00d:	41 b8 20 00 00 00    	mov    r8d,0x20
  f5b013:	48 89 d1             	mov    rcx,rdx
  f5b016:	89 f2                	mov    edx,esi
  f5b018:	89 de                	mov    esi,ebx
  f5b01a:	48 89 c7             	mov    rdi,rax
  f5b01d:	e8 ce 06 00 00       	call   0xf5b6f0
  f5b022:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  f5b025:	83 7d ec 01          	cmp    DWORD PTR [rbp-0x14],0x1
  f5b029:	75 14                	jne    0xf5b03f
  f5b02b:	48 8d 45 c0          	lea    rax,[rbp-0x40]
  f5b02f:	48 89 c7             	mov    rdi,rax
  f5b032:	e8 61 02 4f ff       	call   0x44b298
  f5b037:	48 8b 55 a0          	mov    rdx,QWORD PTR [rbp-0x60]
  f5b03b:	89 02                	mov    DWORD PTR [rdx],eax
  f5b03d:	eb 09                	jmp    0xf5b048
  f5b03f:	48 8b 45 a0          	mov    rax,QWORD PTR [rbp-0x60]
  f5b043:	8b 55 ac             	mov    edx,DWORD PTR [rbp-0x54]
  f5b046:	89 10                	mov    DWORD PTR [rax],edx
  f5b048:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  f5b04b:	48 83 c4 58          	add    rsp,0x58
  f5b04f:	5b                   	pop    rbx
  f5b050:	c9                   	leave
  f5b051:	c3                   	ret
