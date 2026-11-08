
../missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

000000000064c4f2 <.data+0x24c4f2>:
  64c4f2:	55                   	push   rbp
  64c4f3:	48 89 e5             	mov    rbp,rsp
  64c4f6:	53                   	push   rbx
  64c4f7:	48 83 ec 38          	sub    rsp,0x38
  64c4fb:	48 89 7d d8          	mov    QWORD PTR [rbp-0x28],rdi
  64c4ff:	48 89 75 d0          	mov    QWORD PTR [rbp-0x30],rsi
  64c503:	89 55 cc             	mov    DWORD PTR [rbp-0x34],edx
  64c506:	89 4d c8             	mov    DWORD PTR [rbp-0x38],ecx
  64c509:	44 89 45 c4          	mov    DWORD PTR [rbp-0x3c],r8d
  64c50d:	8b 45 c8             	mov    eax,DWORD PTR [rbp-0x38]
  64c510:	89 c2                	mov    edx,eax
  64c512:	c1 e2 0f             	shl    edx,0xf
  64c515:	8b 45 cc             	mov    eax,DWORD PTR [rbp-0x34]
  64c518:	8d 04 02             	lea    eax,[rdx+rax*1]
  64c51b:	66 89 45 ee          	mov    WORD PTR [rbp-0x12],ax
  64c51f:	c6 45 e0 4d          	mov    BYTE PTR [rbp-0x20],0x4d
  64c523:	0f b7 45 ee          	movzx  eax,WORD PTR [rbp-0x12]
  64c527:	66 89 45 e1          	mov    WORD PTR [rbp-0x1f],ax
  64c52b:	8b 45 c4             	mov    eax,DWORD PTR [rbp-0x3c]
  64c52e:	89 45 e3             	mov    DWORD PTR [rbp-0x1d],eax
  64c531:	48 8b 05 90 1f 84 01 	mov    rax,QWORD PTR [rip+0x1841f90]        # 0x1e8e4c8
  64c538:	48 8b 80 20 0b 13 00 	mov    rax,QWORD PTR [rax+0x130b20]
  64c53f:	48 8b 55 d0          	mov    rdx,QWORD PTR [rbp-0x30]
  64c543:	8b 8a fc 02 00 00    	mov    ecx,DWORD PTR [rdx+0x2fc]
  64c549:	48 8d 5d e0          	lea    rbx,[rbp-0x20]
  64c54d:	ba 07 00 00 00       	mov    edx,0x7
  64c552:	48 89 de             	mov    rsi,rbx
  64c555:	89 cf                	mov    edi,ecx
  64c557:	ff d0                	call   rax
  64c559:	48 83 c4 38          	add    rsp,0x38
  64c55d:	5b                   	pop    rbx
  64c55e:	c9                   	leave
  64c55f:	c3                   	ret
