
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000070f453 <.data+0x30f453>:
  70f453:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  70f456:	83 f8 14             	cmp    eax,0x14
  70f459:	76 07                	jbe    0x70f462
  70f45b:	c7 45 ac 14 00 00 00 	mov    DWORD PTR [rbp-0x54],0x14
  70f462:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  70f465:	48 98                	cdqe
  70f467:	48 8d 14 c5 00 00 00 	lea    rdx,[rax*8+0x0]
  70f46e:	00
  70f46f:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f473:	48 8d 48 3c          	lea    rcx,[rax+0x3c]
  70f477:	48 8b 45 b0          	mov    rax,QWORD PTR [rbp-0x50]
  70f47b:	48 89 c6             	mov    rsi,rax
  70f47e:	48 89 cf             	mov    rdi,rcx
  70f481:	e8 42 cb d3 ff       	call   0x44bfc8
  70f486:	8b 45 ac             	mov    eax,DWORD PTR [rbp-0x54]
  70f489:	89 c2                	mov    edx,eax
  70f48b:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f48f:	88 50 34             	mov    BYTE PTR [rax+0x34],dl
  70f492:	48 8b 45 d8          	mov    rax,QWORD PTR [rbp-0x28]
  70f496:	8b 55 c0             	mov    edx,DWORD PTR [rbp-0x40]
  70f499:	89 50 18             	mov    DWORD PTR [rax+0x18],edx
