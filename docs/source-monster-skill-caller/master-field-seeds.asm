
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a5ac0:
  6a5ac0:	48 8b 45 e0          	mov    rax,QWORD PTR [rbp-0x20]
  6a5ac4:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5ac7:	48 83 c0 48          	add    rax,0x48
  6a5acb:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a5ace:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5ad2:	48 83 c2 18          	add    rdx,0x18
  6a5ad6:	8b 75 dc             	mov    esi,DWORD PTR [rbp-0x24]
  6a5ad9:	48 8b 5d e0          	mov    rbx,QWORD PTR [rbp-0x20]
  6a5add:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a5ae3:	49 89 d0             	mov    r8,rdx
  6a5ae6:	b9 00 00 00 00       	mov    ecx,0x0
  6a5aeb:	48 8d 15 7e e6 d0 00 	lea    rdx,[rip+0xd0e67e]        # 13b4170
  6a5af2:	48 89 df             	mov    rdi,rbx
  6a5af5:	ff d0                	call   rax
  6a5af7:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5afb:	8b 40 18             	mov    eax,DWORD PTR [rax+0x18]
  6a5afe:	83 f8 ff             	cmp    eax,0xffffffff
  6a5b01:	75 0b                	jne    6a5b0e
  6a5b03:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5b07:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  6a5b0e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5b12:	8b 48 18             	mov    ecx,DWORD PTR [rax+0x18]
  6a5b15:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6a5b1a:	89 c8                	mov    eax,ecx
  6a5b1c:	f7 ea                	imul   edx
  6a5b1e:	c1 fa 05             	sar    edx,0x5
  6a5b21:	89 c8                	mov    eax,ecx
  6a5b23:	c1 f8 1f             	sar    eax,0x1f
  6a5b26:	29 c2                	sub    edx,eax
  6a5b28:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5b2c:	89 50 1c             	mov    DWORD PTR [rax+0x1c],edx
  6a5b2f:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  6a5b33:	8b 48 18             	mov    ecx,DWORD PTR [rax+0x18]
  6a5b36:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  6a5b3b:	89 c8                	mov    eax,ecx
  6a5b3d:	f7 ea                	imul   edx
  6a5b3f:	c1 fa 05             	sar    edx,0x5
  6a5b42:	89 c8                	mov    eax,ecx
  6a5b44:	c1 f8 1f             	sar    eax,0x1f
  6a5b47:	89 d3                	mov    ebx,edx
  6a5b49:	29 c3                	sub    ebx,eax
  6a5b4b:	89 d8                	mov    eax,ebx
  6a5b4d:	6b c0 64             	imul   eax,eax,0x64
  6a5b50:	89 ca                	mov    edx,ecx
  6a5b52:	29 c2                	sub    edx,eax
  6a5b54:	89 d0                	mov    eax,edx
  6a5b56:	48 8b 55 e8          	mov    rdx,QWORD PTR [rbp-0x18]
  6a5b5a:	89 42 18             	mov    DWORD PTR [rdx+0x18],eax


hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

00000000006a6200:
  6a6200:	55                   	push   rbp
  6a6201:	48 89 e5             	mov    rbp,rsp
  6a6204:	41 54                	push   r12
  6a6206:	53                   	push   rbx
  6a6207:	48 81 ec e0 03 00 00 	sub    rsp,0x3e0
  6a620e:	48 89 bd 38 fc ff ff 	mov    QWORD PTR [rbp-0x3c8],rdi
  6a6215:	48 89 b5 30 fc ff ff 	mov    QWORD PTR [rbp-0x3d0],rsi
  6a621c:	89 95 2c fc ff ff    	mov    DWORD PTR [rbp-0x3d4],edx
  6a6222:	89 8d 28 fc ff ff    	mov    DWORD PTR [rbp-0x3d8],ecx
  6a6228:	83 bd 28 fc ff ff 01 	cmp    DWORD PTR [rbp-0x3d8],0x1
  6a622f:	0f 8e 00 0f 00 00    	jle    6a7135
  6a6235:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a623c:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a623f:	48 83 c0 48          	add    rax,0x48
  6a6243:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a6246:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a624c:	48 63 d0             	movsxd rdx,eax
  6a624f:	48 89 d0             	mov    rax,rdx
  6a6252:	48 c1 e0 02          	shl    rax,0x2
  6a6256:	48 01 d0             	add    rax,rdx
  6a6259:	48 01 c0             	add    rax,rax
  6a625c:	48 01 d0             	add    rax,rdx
  6a625f:	48 c1 e0 05          	shl    rax,0x5
  6a6263:	48 05 94 00 00 00    	add    rax,0x94
  6a6269:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a6270:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a6274:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a627a:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a6281:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a6287:	49 89 d0             	mov    r8,rdx
  6a628a:	b9 00 00 00 00       	mov    ecx,0x0
  6a628f:	48 8d 15 9a e0 d0 00 	lea    rdx,[rip+0xd0e09a]        # 13b4330
  6a6296:	48 89 c7             	mov    rdi,rax
  6a6299:	ff d3                	call   rbx
  6a629b:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62a2:	48 8b 00             	mov    rax,QWORD PTR [rax]
  6a62a5:	48 83 c0 48          	add    rax,0x48
  6a62a9:	48 8b 18             	mov    rbx,QWORD PTR [rax]
  6a62ac:	8b 85 2c fc ff ff    	mov    eax,DWORD PTR [rbp-0x3d4]
  6a62b2:	48 63 d0             	movsxd rdx,eax
  6a62b5:	48 89 d0             	mov    rax,rdx
  6a62b8:	48 c1 e0 02          	shl    rax,0x2
  6a62bc:	48 01 d0             	add    rax,rdx
  6a62bf:	48 01 c0             	add    rax,rax
  6a62c2:	48 01 d0             	add    rax,rdx
  6a62c5:	48 c1 e0 05          	shl    rax,0x5
  6a62c9:	48 05 9c 00 00 00    	add    rax,0x9c
  6a62cf:	48 03 85 38 fc ff ff 	add    rax,QWORD PTR [rbp-0x3c8]
  6a62d6:	48 8d 50 08          	lea    rdx,[rax+0x8]
  6a62da:	8b b5 28 fc ff ff    	mov    esi,DWORD PTR [rbp-0x3d8]
  6a62e0:	48 8b 85 30 fc ff ff 	mov    rax,QWORD PTR [rbp-0x3d0]
  6a62e7:	41 b9 01 00 00 00    	mov    r9d,0x1
  6a62ed:	49 89 d0             	mov    r8,rdx
  6a62f0:	b9 00 00 00 00       	mov    ecx,0x0
  6a62f5:	48 8d 15 40 e0 d0 00 	lea    rdx,[rip+0xd0e040]        # 13b433c
  6a62fc:	48 89 c7             	mov    rdi,rax
  6a62ff:	ff d3                	call   rbx
