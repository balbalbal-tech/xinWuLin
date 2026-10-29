
recovered-main-9417-20261029/toolchain/original-gs/derived.data:     file format elf64-x86-64


Disassembly of section .text:

00000000005e1f5c <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb068e>:
  5e1f5c:	55                   	push   rbp
  5e1f5d:	48 89 e5             	mov    rbp,rsp
  5e1f60:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5e1f64:	c7 45 f0 ff ff ff ff 	mov    DWORD PTR [rbp-0x10],0xffffffff
  5e1f6b:	c7 45 f4 00 00 00 00 	mov    DWORD PTR [rbp-0xc],0x0
  5e1f72:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5e1f79:	eb 76                	jmp    5e1ff1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0723>
  5e1f7b:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5e1f7e:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1f82:	48 63 d2             	movsxd rdx,edx
  5e1f85:	48 83 c2 20          	add    rdx,0x20
  5e1f89:	8b 54 90 04          	mov    edx,DWORD PTR [rax+rdx*4+0x4]
  5e1f8d:	8b 4d f8             	mov    ecx,DWORD PTR [rbp-0x8]
  5e1f90:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1f94:	48 63 c9             	movsxd rcx,ecx
  5e1f97:	48 83 c1 48          	add    rcx,0x48
  5e1f9b:	0f b7 44 48 0c       	movzx  eax,WORD PTR [rax+rcx*2+0xc]
  5e1fa0:	98                   	cwde
  5e1fa1:	83 c0 64             	add    eax,0x64
  5e1fa4:	89 d1                	mov    ecx,edx
  5e1fa6:	0f af c8             	imul   ecx,eax
  5e1fa9:	ba 1f 85 eb 51       	mov    edx,0x51eb851f
  5e1fae:	89 c8                	mov    eax,ecx
  5e1fb0:	f7 ea                	imul   edx
  5e1fb2:	c1 fa 05             	sar    edx,0x5
  5e1fb5:	89 c8                	mov    eax,ecx
  5e1fb7:	c1 f8 1f             	sar    eax,0x1f
  5e1fba:	89 d1                	mov    ecx,edx
  5e1fbc:	29 c1                	sub    ecx,eax
  5e1fbe:	89 c8                	mov    eax,ecx
  5e1fc0:	89 45 fc             	mov    DWORD PTR [rbp-0x4],eax
  5e1fc3:	8b 55 f8             	mov    edx,DWORD PTR [rbp-0x8]
  5e1fc6:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e1fca:	48 63 d2             	movsxd rdx,edx
  5e1fcd:	48 83 c2 1c          	add    rdx,0x1c
  5e1fd1:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e1fd5:	85 c0                	test   eax,eax
  5e1fd7:	7e 14                	jle    5e1fed <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb071f>
  5e1fd9:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5e1fdc:	3b 45 f4             	cmp    eax,DWORD PTR [rbp-0xc]
  5e1fdf:	7e 0c                	jle    5e1fed <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb071f>
  5e1fe1:	8b 45 f8             	mov    eax,DWORD PTR [rbp-0x8]
  5e1fe4:	89 45 f0             	mov    DWORD PTR [rbp-0x10],eax
  5e1fe7:	8b 45 fc             	mov    eax,DWORD PTR [rbp-0x4]
  5e1fea:	89 45 f4             	mov    DWORD PTR [rbp-0xc],eax
  5e1fed:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  5e1ff1:	83 7d f8 02          	cmp    DWORD PTR [rbp-0x8],0x2
  5e1ff5:	0f 9e c0             	setle  al
  5e1ff8:	84 c0                	test   al,al
  5e1ffa:	0f 85 7b ff ff ff    	jne    5e1f7b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb06ad>
  5e2000:	83 7d f0 00          	cmp    DWORD PTR [rbp-0x10],0x0
  5e2004:	78 14                	js     5e201a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb074c>
  5e2006:	8b 55 f0             	mov    edx,DWORD PTR [rbp-0x10]
  5e2009:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5e200d:	48 63 d2             	movsxd rdx,edx
  5e2010:	48 83 c2 1c          	add    rdx,0x1c
  5e2014:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5e2018:	eb 05                	jmp    5e201f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xb0751>
  5e201a:	b8 00 00 00 00       	mov    eax,0x0
  5e201f:	c9                   	leave
  5e2020:	c3                   	ret
