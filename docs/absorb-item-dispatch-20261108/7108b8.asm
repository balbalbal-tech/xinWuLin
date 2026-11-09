
verified-original-gs-derived.data:     file format binary


Disassembly of section .data:

00000000007108b8 <.data+0x3108b8>:
  7108b8:	83 7d 28 00          	cmp    DWORD PTR [rbp+0x28],0x0
  7108bc:	74 7b                	je     0x710939
  7108be:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7108c5:	48 05 38 28 00 00    	add    rax,0x2838
  7108cb:	48 89 c7             	mov    rdi,rax
  7108ce:	e8 0d 59 02 00       	call   0x7361e0
  7108d3:	48 89 85 60 ff ff ff 	mov    QWORD PTR [rbp-0xa0],rax
  7108da:	8b 45 98             	mov    eax,DWORD PTR [rbp-0x68]
  7108dd:	48 98                	cdqe
  7108df:	48 c1 e0 03          	shl    rax,0x3
  7108e3:	48 03 85 48 f8 ff ff 	add    rax,QWORD PTR [rbp-0x7b8]
  7108ea:	0f b7 00             	movzx  eax,WORD PTR [rax]
  7108ed:	98                   	cwde
  7108ee:	89 45 84             	mov    DWORD PTR [rbp-0x7c],eax
  7108f1:	48 8b 85 58 f8 ff ff 	mov    rax,QWORD PTR [rbp-0x7a8]
  7108f8:	48 8d 90 38 28 00 00 	lea    rdx,[rax+0x2838]
  7108ff:	48 8d 45 84          	lea    rax,[rbp-0x7c]
  710903:	48 89 c6             	mov    rsi,rax
  710906:	48 89 d7             	mov    rdi,rdx
  710909:	e8 ac 58 02 00       	call   0x7361ba
  71090e:	48 89 85 70 ff ff ff 	mov    QWORD PTR [rbp-0x90],rax
  710915:	48 8d 95 60 ff ff ff 	lea    rdx,[rbp-0xa0]
  71091c:	48 8d 85 70 ff ff ff 	lea    rax,[rbp-0x90]
  710923:	48 89 d6             	mov    rsi,rdx
  710926:	48 89 c7             	mov    rdi,rax
  710929:	e8 cc 58 02 00       	call   0x7361fa
  71092e:	84 c0                	test   al,al
  710930:	74 07                	je     0x710939
  710932:	b8 01 00 00 00       	mov    eax,0x1
  710937:	eb 05                	jmp    0x71093e
  710939:	b8 00 00 00 00       	mov    eax,0x0
  71093e:	84 c0                	test   al,al
  710940:	0f 84 c7 00 00 00    	je     0x710a0d
