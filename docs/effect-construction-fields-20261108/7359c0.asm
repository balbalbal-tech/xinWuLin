
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000007359c0 <.data+0x3359c0>:
  7359c0:	55                   	push   rbp
  7359c1:	48 89 e5             	mov    rbp,rsp
  7359c4:	48 83 ec 10          	sub    rsp,0x10
  7359c8:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  7359cc:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7359d0:	48 89 c7             	mov    rdi,rax
  7359d3:	e8 ee 42 d8 ff       	call   0x4b9cc6
  7359d8:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7359dc:	48 8b 15 85 57 75 01 	mov    rdx,QWORD PTR [rip+0x1755785]        # 0x1e8b168
  7359e3:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  7359e7:	48 89 10             	mov    QWORD PTR [rax],rdx
  7359ea:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7359ee:	c7 40 18 00 00 00 00 	mov    DWORD PTR [rax+0x18],0x0
  7359f5:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  7359f9:	c7 40 1c 00 00 00 00 	mov    DWORD PTR [rax+0x1c],0x0
  735a00:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a04:	c7 40 20 00 00 00 00 	mov    DWORD PTR [rax+0x20],0x0
  735a0b:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a0f:	c7 40 24 00 00 00 00 	mov    DWORD PTR [rax+0x24],0x0
  735a16:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a1a:	c7 40 28 00 00 00 00 	mov    DWORD PTR [rax+0x28],0x0
  735a21:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a25:	c7 40 2c 00 00 00 00 	mov    DWORD PTR [rax+0x2c],0x0
  735a2c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a30:	c6 40 30 00          	mov    BYTE PTR [rax+0x30],0x0
  735a34:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a38:	c6 40 31 00          	mov    BYTE PTR [rax+0x31],0x0
  735a3c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a40:	c6 40 32 14          	mov    BYTE PTR [rax+0x32],0x14
  735a44:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a48:	c6 40 33 08          	mov    BYTE PTR [rax+0x33],0x8
  735a4c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a50:	c6 40 34 00          	mov    BYTE PTR [rax+0x34],0x0
  735a54:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a58:	c6 40 35 00          	mov    BYTE PTR [rax+0x35],0x0
  735a5c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a60:	c7 40 38 00 00 00 00 	mov    DWORD PTR [rax+0x38],0x0
  735a67:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a6b:	c6 40 36 00          	mov    BYTE PTR [rax+0x36],0x0
  735a6f:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a73:	c6 40 37 00          	mov    BYTE PTR [rax+0x37],0x0
  735a77:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a7b:	c6 80 dc 00 00 00 00 	mov    BYTE PTR [rax+0xdc],0x0
  735a82:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  735a86:	48 83 c0 3c          	add    rax,0x3c
  735a8a:	ba a0 00 00 00       	mov    edx,0xa0
  735a8f:	be 00 00 00 00       	mov    esi,0x0
  735a94:	48 89 c7             	mov    rdi,rax
  735a97:	e8 cc 57 d1 ff       	call   0x44b268
  735a9c:	c9                   	leave
  735a9d:	c3                   	ret
