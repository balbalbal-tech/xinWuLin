
missile-region-audit-20261108/derived.data:     file format binary


Disassembly of section .data:

00000000005d9426 <.data+0x1d9426>:
  5d9426:	55                   	push   rbp
  5d9427:	48 89 e5             	mov    rbp,rsp
  5d942a:	48 83 ec 20          	sub    rsp,0x20
  5d942e:	48 89 7d e8          	mov    QWORD PTR [rbp-0x18],rdi
  5d9432:	48 8b 45 e8          	mov    rax,QWORD PTR [rbp-0x18]
  5d9436:	48 89 c7             	mov    rdi,rax
  5d9439:	e8 a1 0c 00 00       	call   0x5da0df
  5d943e:	48 89 c2             	mov    rdx,rax
  5d9441:	48 8d 45 ff          	lea    rax,[rbp-0x1]
  5d9445:	48 89 d6             	mov    rsi,rdx
  5d9448:	48 89 c7             	mov    rdi,rax
  5d944b:	e8 a2 0c 00 00       	call   0x5da0f2
  5d9450:	c9                   	leave
  5d9451:	c3                   	ret
