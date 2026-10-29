
sha256-ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf:     file format elf64-x86-64


Disassembly of section .text:

00000000005d740e <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5b40>:
  5d740e:	55                   	push   rbp
  5d740f:	48 89 e5             	mov    rbp,rsp
  5d7412:	48 83 ec 30          	sub    rsp,0x30
  5d7416:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  5d741a:	89 75 d4             	mov    DWORD PTR [rbp-0x2c],esi
  5d741d:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d7421:	48 8d 90 08 01 00 00 	lea    rdx,[rax+0x108]
  5d7428:	48 8d 45 d4          	lea    rax,[rbp-0x2c]
  5d742c:	48 89 c6             	mov    rsi,rax
  5d742f:	48 89 d7             	mov    rdi,rdx
  5d7432:	e8 21 c4 f1 ff       	call   4f3858 <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x4b2>
  5d7437:	48 89 45 e0          	mov    QWORD PTR [rbp-0x20],rax
  5d743b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  5d743f:	48 05 08 01 00 00    	add    rax,0x108
  5d7445:	48 89 c7             	mov    rdi,rax
  5d7448:	e8 31 c4 f1 ff       	call   4f387e <_ZNSt3mapIiiSt4lessIiESaISt4pairIKiiEEED1Ev@@Base+0x4d8>
  5d744d:	48 89 45 f0          	mov    QWORD PTR [rbp-0x10],rax
  5d7451:	48 8d 55 f0          	lea    rdx,[rbp-0x10]
  5d7455:	48 8d 45 e0          	lea    rax,[rbp-0x20]
  5d7459:	48 89 d6             	mov    rsi,rdx
  5d745c:	48 89 c7             	mov    rdi,rax
  5d745f:	e8 5a 3b f7 ff       	call   54afbe <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x196f0>
  5d7464:	84 c0                	test   al,al
  5d7466:	74 07                	je     5d746f <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5ba1>
  5d7468:	b8 01 00 00 00       	mov    eax,0x1
  5d746d:	eb 05                	jmp    5d7474 <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0xa5ba6>
  5d746f:	b8 00 00 00 00       	mov    eax,0x0
  5d7474:	c9                   	leave
  5d7475:	c3                   	ret
