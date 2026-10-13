
gs-sync-static-20261013/SO2GameSvrD.unpacked.elf:     file format elf64-x86-64


Disassembly of section .text:

00000000005391ba <_ZN16KPlayerSyncCheck18CheckBoardCastElemEP4KNpc@@Base+0x78ec>:
  5391ba:	55                   	push   rbp
  5391bb:	48 89 e5             	mov    rbp,rsp
  5391be:	48 83 ec 20          	sub    rsp,0x20
  5391c2:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  5391c6:	48 89 75 f0          	mov    QWORD PTR [rbp-0x10],rsi
  5391ca:	48 89 55 e8          	mov    QWORD PTR [rbp-0x18],rdx
  5391ce:	89 4d e4             	mov    DWORD PTR [rbp-0x1c],ecx
  5391d1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5391d5:	48 8b 55 f0          	mov    rdx,QWORD PTR [rbp-0x10]
  5391d9:	48 89 d6             	mov    rsi,rdx
  5391dc:	48 89 c7             	mov    rdi,rax
  5391df:	e8 04 22 f1 ff       	call   44b3e8 <strcpy@plt>
  5391e4:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5391e8:	48 8d 50 40          	lea    rdx,[rax+0x40]
  5391ec:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5391f0:	48 89 c6             	mov    rsi,rax
  5391f3:	48 89 d7             	mov    rdi,rdx
  5391f6:	e8 ed 21 f1 ff       	call   44b3e8 <strcpy@plt>
  5391fb:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5391ff:	8b 55 e4             	mov    edx,DWORD PTR [rbp-0x1c]
  539202:	89 90 80 00 00 00    	mov    DWORD PTR [rax+0x80],edx
  539208:	c9                   	leave
  539209:	c3                   	ret
