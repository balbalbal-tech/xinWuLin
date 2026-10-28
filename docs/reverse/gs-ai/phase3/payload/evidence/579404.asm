
hash-verified-derived-ELF:     file format elf64-x86-64


Disassembly of section .text:

0000000000579404:
  579404:	55                   	push   rbp
  579405:	48 89 e5             	mov    rbp,rsp
  579408:	48 83 ec 10          	sub    rsp,0x10
  57940c:	48 89 7d f8          	mov    QWORD PTR [rbp-0x8],rdi
  579410:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  579414:	48 89 c7             	mov    rdi,rax
  579417:	e8 5c f7 88 00       	call   e08b78
  57941c:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  579420:	48 8b 15 a1 4e 91 01 	mov    rdx,QWORD PTR [rip+0x1914ea1]        # 1e8e2c8
  579427:	48 8d 52 10          	lea    rdx,[rdx+0x10]
  57942b:	48 89 10             	mov    QWORD PTR [rax],rdx
  57942e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  579432:	48 c7 40 20 49 00 00 	mov    QWORD PTR [rax+0x20],0x49
  579439:	00 
  57943a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57943e:	48 c7 40 28 00 00 00 	mov    QWORD PTR [rax+0x28],0x0
  579445:	00 
  579446:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57944a:	48 c7 40 40 71 00 00 	mov    QWORD PTR [rax+0x40],0x71
  579451:	00 
  579452:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  579456:	48 c7 40 48 00 00 00 	mov    QWORD PTR [rax+0x48],0x0
  57945d:	00 
  57945e:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  579462:	48 c7 40 30 59 00 00 	mov    QWORD PTR [rax+0x30],0x59
  579469:	00 
  57946a:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57946e:	48 c7 40 38 00 00 00 	mov    QWORD PTR [rax+0x38],0x0
  579475:	00 
  579476:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  57947a:	48 c7 80 a0 00 00 00 	mov    QWORD PTR [rax+0xa0],0xc1
  579481:	c1 00 00 00 
  579485:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  579489:	48 c7 80 a8 00 00 00 	mov    QWORD PTR [rax+0xa8],0x0
  579490:	00 00 00 00 
  579494:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  579498:	48 c7 80 80 00 00 00 	mov    QWORD PTR [rax+0x80],0xc9
  57949f:	c9 00 00 00 
  5794a3:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5794a7:	48 c7 80 88 00 00 00 	mov    QWORD PTR [rax+0x88],0x0
  5794ae:	00 00 00 00 
  5794b2:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5794b6:	48 c7 80 b0 00 00 00 	mov    QWORD PTR [rax+0xb0],0xa1
  5794bd:	a1 00 00 00 
  5794c1:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5794c5:	48 c7 80 b8 00 00 00 	mov    QWORD PTR [rax+0xb8],0x0
  5794cc:	00 00 00 00 
  5794d0:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5794d4:	48 c7 80 c0 00 00 00 	mov    QWORD PTR [rax+0xc0],0xe1
  5794db:	e1 00 00 00 
  5794df:	48 8b 45 f8          	mov    rax,QWORD PTR [rbp-0x8]
  5794e3:	48 c7 80 c8 00 00 00 	mov    QWORD PTR [rax+0xc8],0x0
  5794ea:	00 00 00 00 
  5794ee:	c9                   	leave
  5794ef:	c3                   	ret
