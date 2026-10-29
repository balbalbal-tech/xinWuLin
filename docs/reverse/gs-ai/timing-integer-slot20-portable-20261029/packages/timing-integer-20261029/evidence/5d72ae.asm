
sha256-ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d72ae <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa59e0>:
  5d72ae:	55                   	push   rbp
  5d72af:	48 89 e5             	mov    rbp,rsp
  5d72b2:	48 83 ec 20          	sub    rsp,0x20
  5d72b6:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d72ba:	89 75 e4             	mov    DWORD PTR [rbp-0x1c],esi
  5d72bd:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  5d72c0:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d72c4:	89 d6                	mov    esi,edx
  5d72c6:	48 89 c7             	mov    rdi,rax
  5d72c9:	e8 40 01 00 00       	call   5d740e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5b40>
  5d72ce:	85 c0                	test   eax,eax
  5d72d0:	0f 95 c0             	setne  al
  5d72d3:	84 c0                	test   al,al
  5d72d5:	74 5e                	je     5d7335 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a67>
  5d72d7:	c7 45 f8 00 00 00 00 	mov    DWORD PTR [rbp-0x8],0x0
  5d72de:	eb 4a                	jmp    5d732a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a5c>
  5d72e0:	c7 45 fc 00 00 00 00 	mov    DWORD PTR [rbp-0x4],0x0
  5d72e7:	eb 32                	jmp    5d731b <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a4d>
  5d72e9:	8b 4d f8             	mov    ecx,DWORD PTR [rbp-0x8]
  5d72ec:	8b 55 fc             	mov    edx,DWORD PTR [rbp-0x4]
  5d72ef:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d72f3:	48 63 d2             	movsxd rdx,edx
  5d72f6:	48 63 c9             	movsxd rcx,ecx
  5d72f9:	48 01 c9             	add    rcx,rcx
  5d72fc:	48 8d 14 11          	lea    rdx,[rcx+rdx*1]
  5d7300:	48 81 c2 cc 00 00 00 	add    rdx,0xcc
  5d7307:	8b 44 90 08          	mov    eax,DWORD PTR [rax+rdx*4+0x8]
  5d730b:	3b 45 e4             	cmp    eax,DWORD PTR [rbp-0x1c]
  5d730e:	75 07                	jne    5d7317 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a49>
  5d7310:	b8 01 00 00 00       	mov    eax,0x1
  5d7315:	eb 23                	jmp    5d733a <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a6c>
  5d7317:	83 45 fc 01          	add    DWORD PTR [rbp-0x4],0x1
  5d731b:	83 7d fc 01          	cmp    DWORD PTR [rbp-0x4],0x1
  5d731f:	0f 9e c0             	setle  al
  5d7322:	84 c0                	test   al,al
  5d7324:	75 c3                	jne    5d72e9 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a1b>
  5d7326:	83 45 f8 01          	add    DWORD PTR [rbp-0x8],0x1
  5d732a:	83 7d f8 0f          	cmp    DWORD PTR [rbp-0x8],0xf
  5d732e:	0f 9e c0             	setle  al
  5d7331:	84 c0                	test   al,al
  5d7333:	75 ab                	jne    5d72e0 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5a12>
  5d7335:	b8 00 00 00 00       	mov    eax,0x0
  5d733a:	c9                   	leave
  5d733b:	c3                   	ret
