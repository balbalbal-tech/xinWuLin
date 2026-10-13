
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005331aa <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x18dc>:
  5331aa:	55                   	push   rbp
  5331ab:	48 89 e5             	mov    rbp,rsp
  5331ae:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5331b2:	89 75 f4             	mov    DWORD PTR [rbp-0xc],esi
  5331b5:	89 55 f0             	mov    DWORD PTR [rbp-0x10],edx
  5331b8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5331bc:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5331c3:	3c 04                	cmp    al,0x4
  5331c5:	7e 0a                	jle    5331d1 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x1903>
  5331c7:	b8 00 00 00 00       	mov    eax,0x0
  5331cc:	e9 99 00 00 00       	jmp    53326a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x199c>
  5331d1:	8b 4d f4             	mov    ecx,DWORD PTR [rbp-0xc]
  5331d4:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  5331d7:	89 c2                	mov    edx,eax
  5331d9:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5331dd:	48 63 c9             	movsxd rcx,ecx
  5331e0:	48 81 c1 b8 00 00 00 	add    rcx,0xb8
  5331e7:	66 89 54 48 0c       	mov    WORD PTR [rax+rcx*2+0xc],dx
  5331ec:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5331f0:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  5331f7:	0f be c0             	movsx  eax,al
  5331fa:	8d 0c 00             	lea    ecx,[rax+rax*1]
  5331fd:	8b 55 f4             	mov    edx,DWORD PTR [rbp-0xc]
  533200:	48 8b 05 81 a7 95 01 	mov    rax,QWORD PTR [rip+0x195a781]        # 1e8d988 <_ZN16KPlayerSyncCheck13ms_eSyncTypesE@@Base-0x7bd8>
  533207:	48 63 d2             	movsxd rdx,edx
  53320a:	8b 04 90             	mov    eax,DWORD PTR [rax+rdx*4]
  53320d:	89 c2                	mov    edx,eax
  53320f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533213:	48 63 c9             	movsxd rcx,ecx
  533216:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  53321d:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  533222:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533226:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  53322d:	0f be c0             	movsx  eax,al
  533230:	01 c0                	add    eax,eax
  533232:	8d 48 01             	lea    ecx,[rax+0x1]
  533235:	8b 45 f0             	mov    eax,DWORD PTR [rbp-0x10]
  533238:	89 c2                	mov    edx,eax
  53323a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53323e:	48 63 c9             	movsxd rcx,ecx
  533241:	48 81 c1 d0 00 00 00 	add    rcx,0xd0
  533248:	66 89 54 48 08       	mov    WORD PTR [rax+rcx*2+0x8],dx
  53324d:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  533251:	0f b6 80 bc 01 00 00 	movzx  eax,BYTE PTR [rax+0x1bc]
  533258:	8d 50 01             	lea    edx,[rax+0x1]
  53325b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  53325f:	88 90 bc 01 00 00    	mov    BYTE PTR [rax+0x1bc],dl
  533265:	b8 01 00 00 00       	mov    eax,0x1
  53326a:	c9                   	leave
  53326b:	c3                   	ret
