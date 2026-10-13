
SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

0000000000668da4:
  668da4:	55                   	push   rbp
  668da5:	48 89 e5             	mov    rbp,rsp
  668da8:	53                   	push   rbx
  668da9:	48 83 ec 58          	sub    rsp,0x58
  668dad:	48 89 7d c8          	mov    QWORD PTR [rbp-0x38],rdi
  668db1:	89 75 c4             	mov    DWORD PTR [rbp-0x3c],esi
  668db4:	48 89 55 b8          	mov    QWORD PTR [rbp-0x48],rdx
  668db8:	89 4d b4             	mov    DWORD PTR [rbp-0x4c],ecx
  668dbb:	48 8b 45 b8          	mov    rax,QWORD PTR [rbp-0x48]
  668dbf:	48 89 45 d0          	mov    QWORD PTR [rbp-0x30],rax
  668dc3:	48 8b 05 fe 56 82 01 	mov    rax,QWORD PTR [rip+0x18256fe]        # 1e8e4c8
  668dca:	48 8b 80 e0 a9 12 00 	mov    rax,QWORD PTR [rax+0x12a9e0]
  668dd1:	8b 55 c4             	mov    edx,DWORD PTR [rbp-0x3c]
  668dd4:	89 d6                	mov    esi,edx
  668dd6:	48 89 c7             	mov    rdi,rax
  668dd9:	e8 5e c1 e6 ff       	call   4d4f3c
  668dde:	48 89 45 d8          	mov    QWORD PTR [rbp-0x28],rax
  668de2:	48 83 7d d8 00       	cmp    QWORD PTR [rbp-0x28],0x0
  668de7:	0f 84 20 03 00 00    	je     66910d
  668ded:	48 8b 05 d4 56 82 01 	mov    rax,QWORD PTR [rip+0x18256d4]        # 1e8e4c8
  668df4:	8b 50 1c             	mov    edx,DWORD PTR [rax+0x1c]
  668df7:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  668dfb:	8b 80 a4 71 08 00    	mov    eax,DWORD PTR [rax+0x871a4]
  668e01:	89 d1                	mov    ecx,edx
  668e03:	29 c1                	sub    ecx,eax
  668e05:	89 c8                	mov    eax,ecx
  668e07:	89 45 e4             	mov    DWORD PTR [rbp-0x1c],eax
  668e0a:	83 7d e4 2d          	cmp    DWORD PTR [rbp-0x1c],0x2d
  668e0e:	0f 8e c2 02 00 00    	jle    6690d6
  668e14:	81 7d e4 86 00 00 00 	cmp    DWORD PTR [rbp-0x1c],0x86
  668e1b:	0f 8f b5 02 00 00    	jg     6690d6
  668e21:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668e25:	8b 40 01             	mov    eax,DWORD PTR [rax+0x1]
  668e28:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  668e2c:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  668e33:	89 c6                	mov    esi,eax
  668e35:	48 89 d7             	mov    rdi,rdx
  668e38:	e8 d9 cf 0f 00       	call   765e16
  668e3d:	89 45 e8             	mov    DWORD PTR [rbp-0x18],eax
  668e40:	83 7d e8 00          	cmp    DWORD PTR [rbp-0x18],0x0
  668e44:	0f 8e 8c 02 00 00    	jle    6690d6
  668e4a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668e4e:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  668e51:	85 c0                	test   eax,eax
  668e53:	0f 84 89 00 00 00    	je     668ee2
  668e59:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668e5d:	8b 40 05             	mov    eax,DWORD PTR [rax+0x5]
  668e60:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  668e64:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  668e6b:	89 c6                	mov    esi,eax
  668e6d:	48 89 d7             	mov    rdi,rdx
  668e70:	e8 a1 cf 0f 00       	call   765e16
  668e75:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  668e78:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  668e7c:	7e 64                	jle    668ee2
  668e7e:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  668e81:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  668e85:	48 63 d0             	movsxd rdx,eax
  668e88:	48 89 d0             	mov    rax,rdx
  668e8b:	48 c1 e0 02          	shl    rax,0x2
  668e8f:	48 01 d0             	add    rax,rdx
  668e92:	48 c1 e0 02          	shl    rax,0x2
  668e96:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  668e9a:	48 05 40 06 00 00    	add    rax,0x640
  668ea0:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  668ea3:	89 c1                	mov    ecx,eax
  668ea5:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  668ea8:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  668eac:	48 63 d0             	movsxd rdx,eax
  668eaf:	48 89 d0             	mov    rax,rdx
  668eb2:	48 c1 e0 02          	shl    rax,0x2
  668eb6:	48 01 d0             	add    rax,rdx
  668eb9:	48 c1 e0 02          	shl    rax,0x2
  668ebd:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  668ec1:	48 05 40 06 00 00    	add    rax,0x640
  668ec7:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  668eca:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  668ecd:	89 c6                	mov    esi,eax
  668ecf:	48 8b 05 f2 55 82 01 	mov    rax,QWORD PTR [rip+0x18255f2]        # 1e8e4c8
  668ed6:	48 8d b8 18 b1 12 00 	lea    rdi,[rax+0x12b118]
  668edd:	e8 f8 e9 15 00       	call   7c78da
  668ee2:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668ee6:	8b 40 09             	mov    eax,DWORD PTR [rax+0x9]
  668ee9:	85 c0                	test   eax,eax
  668eeb:	0f 84 89 00 00 00    	je     668f7a
  668ef1:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668ef5:	8b 40 09             	mov    eax,DWORD PTR [rax+0x9]
  668ef8:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  668efc:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  668f03:	89 c6                	mov    esi,eax
  668f05:	48 89 d7             	mov    rdi,rdx
  668f08:	e8 09 cf 0f 00       	call   765e16
  668f0d:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  668f10:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  668f14:	7e 64                	jle    668f7a
  668f16:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  668f19:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  668f1d:	48 63 d0             	movsxd rdx,eax
  668f20:	48 89 d0             	mov    rax,rdx
  668f23:	48 c1 e0 02          	shl    rax,0x2
  668f27:	48 01 d0             	add    rax,rdx
  668f2a:	48 c1 e0 02          	shl    rax,0x2
  668f2e:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  668f32:	48 05 40 06 00 00    	add    rax,0x640
  668f38:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  668f3b:	89 c1                	mov    ecx,eax
  668f3d:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  668f40:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  668f44:	48 63 d0             	movsxd rdx,eax
  668f47:	48 89 d0             	mov    rax,rdx
  668f4a:	48 c1 e0 02          	shl    rax,0x2
  668f4e:	48 01 d0             	add    rax,rdx
  668f51:	48 c1 e0 02          	shl    rax,0x2
  668f55:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  668f59:	48 05 40 06 00 00    	add    rax,0x640
  668f5f:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  668f62:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  668f65:	89 c6                	mov    esi,eax
  668f67:	48 8b 05 5a 55 82 01 	mov    rax,QWORD PTR [rip+0x182555a]        # 1e8e4c8
  668f6e:	48 8d b8 18 b1 12 00 	lea    rdi,[rax+0x12b118]
  668f75:	e8 60 e9 15 00       	call   7c78da
  668f7a:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668f7e:	8b 40 0d             	mov    eax,DWORD PTR [rax+0xd]
  668f81:	85 c0                	test   eax,eax
  668f83:	0f 84 89 00 00 00    	je     669012
  668f89:	48 8b 45 d0          	mov    rax,QWORD PTR [rbp-0x30]
  668f8d:	8b 40 0d             	mov    eax,DWORD PTR [rax+0xd]
  668f90:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  668f94:	48 81 c2 a8 03 00 00 	add    rdx,0x3a8
  668f9b:	89 c6                	mov    esi,eax
  668f9d:	48 89 d7             	mov    rdi,rdx
  668fa0:	e8 71 ce 0f 00       	call   765e16
  668fa5:	89 45 ec             	mov    DWORD PTR [rbp-0x14],eax
  668fa8:	83 7d ec 00          	cmp    DWORD PTR [rbp-0x14],0x0
  668fac:	7e 64                	jle    669012
  668fae:	8b 45 ec             	mov    eax,DWORD PTR [rbp-0x14]
  668fb1:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  668fb5:	48 63 d0             	movsxd rdx,eax
  668fb8:	48 89 d0             	mov    rax,rdx
  668fbb:	48 c1 e0 02          	shl    rax,0x2
  668fbf:	48 01 d0             	add    rax,rdx
  668fc2:	48 c1 e0 02          	shl    rax,0x2
  668fc6:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  668fca:	48 05 40 06 00 00    	add    rax,0x640
  668fd0:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  668fd3:	89 c1                	mov    ecx,eax
  668fd5:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  668fd8:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  668fdc:	48 63 d0             	movsxd rdx,eax
  668fdf:	48 89 d0             	mov    rax,rdx
  668fe2:	48 c1 e0 02          	shl    rax,0x2
  668fe6:	48 01 d0             	add    rax,rdx
  668fe9:	48 c1 e0 02          	shl    rax,0x2
  668fed:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  668ff1:	48 05 40 06 00 00    	add    rax,0x640
  668ff7:	8b 50 10             	mov    edx,DWORD PTR [rax+0x10]
  668ffa:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  668ffd:	89 c6                	mov    esi,eax
  668fff:	48 8b 05 c2 54 82 01 	mov    rax,QWORD PTR [rip+0x18254c2]        # 1e8e4c8
  669006:	48 8d b8 18 b1 12 00 	lea    rdi,[rax+0x12b118]
  66900d:	e8 c8 e8 15 00       	call   7c78da
  669012:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  669015:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  669019:	48 63 d0             	movsxd rdx,eax
  66901c:	48 89 d0             	mov    rax,rdx
  66901f:	48 c1 e0 02          	shl    rax,0x2
  669023:	48 01 d0             	add    rax,rdx
  669026:	48 c1 e0 02          	shl    rax,0x2
  66902a:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  66902e:	48 05 40 06 00 00    	add    rax,0x640
  669034:	8b 70 1c             	mov    esi,DWORD PTR [rax+0x1c]
  669037:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  66903a:	48 8b 4d d8          	mov    rcx,QWORD PTR [rbp-0x28]
  66903e:	48 63 d0             	movsxd rdx,eax
  669041:	48 89 d0             	mov    rax,rdx
  669044:	48 c1 e0 02          	shl    rax,0x2
  669048:	48 01 d0             	add    rax,rdx
  66904b:	48 c1 e0 02          	shl    rax,0x2
  66904f:	48 8d 04 01          	lea    rax,[rcx+rax*1]
  669053:	48 05 40 06 00 00    	add    rax,0x640
  669059:	8b 48 18             	mov    ecx,DWORD PTR [rax+0x18]
  66905c:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  66905f:	48 8b 5d d8          	mov    rbx,QWORD PTR [rbp-0x28]
  669063:	48 63 d0             	movsxd rdx,eax
  669066:	48 89 d0             	mov    rax,rdx
  669069:	48 c1 e0 02          	shl    rax,0x2
  66906d:	48 01 d0             	add    rax,rdx
  669070:	48 c1 e0 02          	shl    rax,0x2
  669074:	48 8d 04 03          	lea    rax,[rbx+rax*1]
  669078:	48 05 40 06 00 00    	add    rax,0x640
  66907e:	8b 58 14             	mov    ebx,DWORD PTR [rax+0x14]
  669081:	8b 45 e8             	mov    eax,DWORD PTR [rbp-0x18]
  669084:	48 8b 7d d8          	mov    rdi,QWORD PTR [rbp-0x28]
  669088:	48 63 d0             	movsxd rdx,eax
  66908b:	48 89 d0             	mov    rax,rdx
  66908e:	48 c1 e0 02          	shl    rax,0x2
  669092:	48 01 d0             	add    rax,rdx
  669095:	48 c1 e0 02          	shl    rax,0x2
  669099:	48 8d 04 07          	lea    rax,[rdi+rax*1]
  66909d:	48 05 40 06 00 00    	add    rax,0x640
  6690a3:	8b 40 10             	mov    eax,DWORD PTR [rax+0x10]
  6690a6:	48 8b 55 d8          	mov    rdx,QWORD PTR [rbp-0x28]
  6690aa:	c7 44 24 08 00 00 00 	mov    DWORD PTR [rsp+0x8],0x0
  6690b1:	00 
  6690b2:	c7 04 24 01 00 00 00 	mov    DWORD PTR [rsp],0x1
  6690b9:	49 89 d1             	mov    r9,rdx
  6690bc:	41 89 f0             	mov    r8d,esi
  6690bf:	89 da                	mov    edx,ebx
  6690c1:	89 c6                	mov    esi,eax
  6690c3:	48 8b 05 1e 39 82 01 	mov    rax,QWORD PTR [rip+0x182391e]        # 1e8c9e8
  6690ca:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6690d1:	e8 4c 23 fe ff       	call   64b422
  6690d6:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  6690da:	8b 80 fc 02 00 00    	mov    eax,DWORD PTR [rax+0x2fc]
  6690e0:	b9 00 00 00 00       	mov    ecx,0x0
  6690e5:	ba 14 00 00 00       	mov    edx,0x14
  6690ea:	89 c6                	mov    esi,eax
  6690ec:	48 8b 05 f5 38 82 01 	mov    rax,QWORD PTR [rip+0x18238f5]        # 1e8c9e8
  6690f3:	48 8d b8 50 29 00 00 	lea    rdi,[rax+0x2950]
  6690fa:	e8 7b 66 fe ff       	call   64f77a
  6690ff:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  669103:	c7 80 a4 71 08 00 00 	mov    DWORD PTR [rax+0x871a4],0x0
  66910a:	00 00 00 
  66910d:	48 83 c4 58          	add    rsp,0x58
  669111:	5b                   	pop    rbx
  669112:	c9                   	leave
  669113:	c3                   	ret
